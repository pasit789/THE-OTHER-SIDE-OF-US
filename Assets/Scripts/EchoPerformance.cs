using UnityEngine;
using System.Collections.Generic;

public sealed class EchoPerformance : MonoBehaviour
{
    readonly List<(Transform bone, Quaternion rest, float phase, float amplitude)> limbs = new();
    AudioSource sound;
    Light glow;
    readonly List<Transform> shards = new();
    readonly List<AudioClip> notes = new();
    float flashUntil;
    Vector3 origin;
    bool mask;

    public void Prepare(bool boss, Vector3 anchor)
    {
        origin = anchor;
        mask = boss;
        var skin = GetComponentInChildren<SkinnedMeshRenderer>();
        skin.updateWhenOffscreen = true;
        foreach (var bone in skin.bones)
        {
            if (bone.name == "Core") continue;
            bool opposite = bone.name.EndsWith("_-1") ^ bone.name.Contains("_-1_");
            limbs.Add((bone,bone.localRotation,mask ? limbs.Count * .9f : opposite ? Mathf.PI : 0,
                bone.name.StartsWith("Knee") ? -23 : 13));
        }
        sound = gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        foreach (float hz in new[]{116f,196f,330f,494f,220f,440f})
        {
            var samples = new float[44100];
            for (int i=0;i<samples.Length;i++)
            {
                float t = i / 22050f;
                float angle = 2 * Mathf.PI * hz * t;
                float envelope = Mathf.Min(1,t*90) * Mathf.Exp(-t * (hz < 200 ? 9 : 3));
                samples[i] = .23f * envelope * (Mathf.Sin(angle) + .37f*Mathf.Sin(angle*2.01f));
            }
            var clip = AudioClip.Create("Echo " + hz,samples.Length,1,22050,false);
            clip.SetData(samples,0);
            notes.Add(clip);
        }
        var lamp = new GameObject("Echo fill").transform;
        lamp.SetParent(transform,false);
        lamp.localPosition = new Vector3(.55f,1.55f,1.15f);
        glow = lamp.gameObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.range = 4;
        glow.intensity = 0;
        if (!mask) return;
        for (int i=0;i<24;i++)
        {
            var piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piece.name = "Mask fragment";
            piece.GetComponent<Collider>().enabled = false;
            piece.GetComponent<Renderer>().sharedMaterial = Resources.Load<Material>("Echoes/Porcelain");
            piece.SetActive(false);
            shards.Add(piece.transform);
        }
    }

    public void Cue(EchoBattle.Move move, bool won, bool peaceful)
    {
        flashUntil = Time.time + .42f;
        glow.color = move == EchoBattle.Move.Attack ? new Color(1,.27f,.13f) : new Color(.35f,.85f,1);
        sound.PlayOneShot(notes[(int)move]);
        if (!won) return;
        sound.PlayOneShot(notes[peaceful ? 5 : 0]);
        sound.PlayOneShot(notes[peaceful ? 2 : 4]);
    }

    public void Animate(float hit, float fall)
    {
        glow.intensity = (mask ? .4f : 2.2f) + 8 * Mathf.Clamp01((flashUntil-Time.time)/.42f);
        foreach (var limb in limbs)
        {
            float cycle = Mathf.Sin(Time.time * (mask ? 2 : 6) + limb.phase);
            limb.bone.localRotation = limb.rest * Quaternion.AngleAxis(
                limb.amplitude * (cycle + hit + fall*2),Vector3.right);
        }
    }

    public void Finale(float t, bool peaceful)
    {
        float spread = Mathf.SmoothStep(0,1,t);
        for (int i=0;i<shards.Count;i++)
        {
            var piece = shards[i];
            piece.gameObject.SetActive(true);
            float angle = i * 2.4f + spread;
            float radius = (.5f + i%5*.29f) * spread;
            float y = peaceful ? 1 + spread*(1+i%7*.45f) :
                Mathf.Max(.04f,1.2f + spread*(i%4)*.5f - 6*spread*spread);
            piece.position = origin + new Vector3(Mathf.Cos(angle)*radius,y,Mathf.Sin(angle)*radius);
            piece.rotation = Quaternion.Euler(360*spread+i*13,i*25,peaceful ? 45 : 0);
            piece.localScale = new Vector3(.12f,.035f,.18f) * (peaceful ? 1-spread : 1);
        }
    }

    public void ClearFinale()
    {
        foreach (var shard in shards) shard.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        foreach (var shard in shards) if (shard) Destroy(shard.gameObject);
        foreach (var clip in notes) Destroy(clip);
    }
}
