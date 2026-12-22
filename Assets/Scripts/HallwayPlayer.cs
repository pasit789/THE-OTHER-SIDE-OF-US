using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class HallwayPlayer : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [Header("Dialogue Text")]
    [SerializeField, TextArea(2, 5)] private string notebookLine = "มีรอยเขียนจาง ๆ อยู่อีกด้านของหน้านี้";

    [SerializeField] private GameObject worldBScenery;
    [SerializeField] private GameObject[] worldAGardenProps;

    [SerializeField, TextArea] private string talkLine;
    [SerializeField, TextArea] private string memoryLine;
    [SerializeField, TextArea] private string peacefulEnding;
    [SerializeField, TextArea] private string forceEnding;
    public string EndingLine(bool peace) => (peace ? peacefulEnding : forceEnding) ?? "";
    public string BattleLine(EchoBattle.Move move) => move switch
    {
        EchoBattle.Move.Talk => talkLine ?? "",
        EchoBattle.Move.Memory => memoryLine ?? "",
        _ => ""
    };

    private CharacterController controller;
    private PrototypeThirdPerson movement;
    private bool otherWorld;
    private HallwayLightPuzzle puzzle;
    private DeskRepair repair;
    private LibraryMemories library;
    public bool IsOtherWorld => otherWorld;
    private Camera view;
    private Collider notebook;
    private bool lookingAtNotebook;
    private string notebookChoice;
    private GUIStyle notebookText, notebookButton;

    private void PlaceNotebook()
    {
        string surfaceName = gameObject.scene.name == "Hallway_Prototype" ? "Reading table" : "Meeting bench seat";
        var surface = GameObject.Find(surfaceName);
        if (!surface) return;
        var bounds = surface.GetComponent<Renderer>().bounds;
        var book = GameObject.CreatePrimitive(PrimitiveType.Cube);
        book.name = "World notebook";
        book.transform.position = new Vector3(bounds.center.x, bounds.max.y + .025f, bounds.center.z);
        book.transform.localScale = new Vector3(.38f, .05f, .29f);
        book.GetComponent<Renderer>().material.color = new Color(.85f, .65f, .28f);
        notebook = book.GetComponent<Collider>();
    }

    private void CloseNotebook(bool cross)
    {
        if (cross && !TrySwitchWorld()) return;
        notebookChoice = null;
        SetCursor(true);
    }

    private Light[] sceneLights;
    private Color[] originalLightColors;
    private float[] originalLightIntensities;
    private Color originalAmbientLight;
    private UnityEngine.Rendering.AmbientMode originalAmbientMode;
    private Color originalBackground;
    private CameraClearFlags originalClearFlags;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>().transform;
    }

    private void Start()
    {
        gameObject.AddComponent<EchoDirector>();
        view = playerCamera.GetComponent<Camera>();
        movement = PrototypeThirdPerson.Attach(controller, view);
        sceneLights = FindObjectsByType<Light>();
        originalLightColors = new Color[sceneLights.Length];
        originalLightIntensities = new float[sceneLights.Length];
        for (int i = 0; i < sceneLights.Length; i++)
        {
            originalLightColors[i] = sceneLights[i].color;
            originalLightIntensities[i] = sceneLights[i].intensity;
        }
        originalAmbientLight = RenderSettings.ambientLight;
        originalAmbientMode = RenderSettings.ambientMode;
        originalBackground = view.backgroundColor;
        originalClearFlags = view.clearFlags;
        otherWorld = PrototypeProgress.OtherWorld;
        puzzle = FindFirstObjectByType<HallwayLightPuzzle>();
        ApplyWorld();
        if (puzzle != null) puzzle.Initialize(this);
        PlaceNotebook();
        SetCursor(true);
        if (gameObject.scene.name == "Hallway_Prototype") {
            library = gameObject.AddComponent<LibraryMemories>();
            library.Setup();
            repair = gameObject.AddComponent<DeskRepair>();
            repair.Setup(view);
            HallwayWanderer.SpawnCrowd(this);
        }
    }

    private void ApplyWorld()
    {
        if (worldBScenery) worldBScenery.SetActive(otherWorld);
        if (worldAGardenProps != null)
            foreach (var prop in worldAGardenProps)
                if (prop) prop.SetActive(!otherWorld);

        for (int i = 0; i < sceneLights.Length; i++)
        {
            if (sceneLights[i] == null) continue;
            sceneLights[i].color = otherWorld ? new Color(.45f, .6f, 1f) : originalLightColors[i];
            sceneLights[i].intensity = originalLightIntensities[i] * (otherWorld ? .45f : 1f);
        }
        RenderSettings.ambientMode = otherWorld ? UnityEngine.Rendering.AmbientMode.Flat : originalAmbientMode;
        RenderSettings.ambientLight = otherWorld ? new Color(.15f, .2f, .4f) : originalAmbientLight;
        view.clearFlags = otherWorld ? CameraClearFlags.SolidColor : originalClearFlags;
        view.backgroundColor = otherWorld ? new Color(.05f, .08f, .2f) : originalBackground;
        RenderSettings.fog = otherWorld;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = view.backgroundColor;
        RenderSettings.fogDensity = .033f;
        if (puzzle != null) puzzle.RefreshWorld();
        if (repair != null) repair.Refresh();
        if (library) library.Refresh();
    }

    public bool TrySwitchWorld()
    {
        if (SceneFadeTransition.IsTransitioning) return false;
        bool target = !otherWorld;
        if ((repair != null && repair.Open) || (library && library.Open)) return false;
        if (puzzle != null && !puzzle.CanSwitchTo(target, controller))
        {
            repair?.WarnGateOverlap();
            return false;
        }
        otherWorld = target;
        PrototypeProgress.OtherWorld = target;
        ApplyWorld();
        return true;
    }

    private void Update()
    {
        if (EchoDirector.Busy || SceneFadeTransition.IsTransitioning) return;
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (library && library.Open)
        {
            library.Handle(keyboard);
            if (!library.Open) SetCursor(true);
            return;
        }
        if (notebookChoice != null)
        {
            if (library && library.Ready && keyboard.digit3Key.wasPressedThisFrame) BeginLibrary();
            else if (keyboard.digit1Key.wasPressedThisFrame) CloseNotebook(true);
            else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame) CloseNotebook(false);
            return;
        }
        lookingAtNotebook = Exploring && (Application.isBatchMode || Cursor.lockState == CursorLockMode.Locked) && !(repair != null && repair.Open)
            && PrototypeThirdPerson.InteractionRay(view, out var hit) && hit.collider == notebook;
        if (lookingAtNotebook && keyboard.eKey.wasPressedThisFrame)
        {
            notebookChoice = PrototypeProgress.OpenNotebook();
            SetCursor(false);
            return;
        }
        if (library && Exploring && !repair.Open && library.Search(view,keyboard)) return;
        if (repair != null && repair.HandleInput(keyboard)) return;
        if (keyboard.escapeKey.wasPressedThisFrame)
            SetCursor(Cursor.lockState != CursorLockMode.Locked);
        if (Cursor.lockState != CursorLockMode.Locked) return;

        movement.Tick(keyboard);
    }

    public bool Exploring { get; private set; }
    private void SetCursor(bool locked)
    {
        Exploring = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void OnDisable() => SetCursor(false);

    private void BeginLibrary()
    {
        notebookChoice = null;
        library.Begin();
    }

    private void OnGUI()
    {
        if (EchoDirector.Busy || SceneFadeTransition.IsTransitioning) return;
        if (repair != null && repair.Open) return;
                if (notebookText == null)
        {
            var font = Font.CreateDynamicFontFromOSFont(new[]{"Tahoma","Arial"},20);
            notebookText = new GUIStyle(GUI.skin.label){font=font,fontSize=20,wordWrap=true};
            notebookButton = new GUIStyle(GUI.skin.button){font=font,fontSize=20};
        }
        if (library && notebookChoice == null && (Exploring || library.Open))
        {
            bool wasOpen = library.Open;
            library.Draw(view,notebookText,notebookButton);
            if (wasOpen)
            {
                if (!library.Open) SetCursor(true);
                return;
            }
        }
        if (notebookChoice != null)
        {
float width = Mathf.Min(680, Screen.width - 32);
            float textHeight = notebookText.CalcHeight(new GUIContent(notebookLine), width - 16);
            float height = Mathf.Max(120, textHeight + 52);
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2, Screen.height - height - 20, width, height), GUI.skin.box);
            GUILayout.Label(notebookLine, notebookText);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(notebookChoice, notebookButton)) CloseNotebook(true);
            if (library && library.Ready && GUILayout.Button("3 · เรียงความทรงจำ",notebookButton)) BeginLibrary();
            if (GUILayout.Button("ปิดสมุด", notebookButton)) CloseNotebook(false);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
            return;
        }
        if (lookingAtNotebook) PrototypeThirdPerson.DrawInteractionKey(view, notebook);
        GUI.Box(new Rect(16, 16, Mathf.Min(420, Screen.width * .46f), 70), UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Replace("_Prototype", "").ToUpperInvariant() +
            (otherWorld ? " / OTHER WORLD (B)" : " / REAL WORLD (A)") +
            "\nWASD - Walk    Mouse - Look    Esc - Cursor\nLeft Shift - Run");
        if (Cursor.lockState != CursorLockMode.Locked &&
            GUI.Button(new Rect(16, 94, 160, 36), "Resume"))
            SetCursor(true);
    }
}
