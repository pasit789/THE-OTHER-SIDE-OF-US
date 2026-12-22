using UnityEngine;

public sealed class EchoBattle
{
    public int Health { get; private set; } = 12;
    public int Resistance { get; private set; }
    public int Calm { get; private set; }
    public int Goal { get; }
    public int Turn { get; private set; }
    public bool UsedMemory { get; private set; }
    public bool Peace => Calm >= Goal;
    public bool Won => Peace || Resistance <= 0;
    public int Intent => Turn % 3 == 1 ? 6 : 2;
    public enum Move { Attack, Defend, Talk, Memory }

    public EchoBattle(bool boss, int trust)
    {
        Resistance = boss ? 16 : 9;
        Goal = boss ? 10 : 6;
        Calm = boss ? trust : 0;
    }

    public bool Play(Move move, bool memory)
    {
        if (Won || Health <= 0) return false;
        switch (move)
        {
            case Move.Attack:
                Resistance -= 3;
                Calm = Mathf.Max(0, Calm - 1);
                break;
            case Move.Defend:
                Health = Mathf.Min(12, Health + 1);
                break;
            case Move.Talk:
                Calm += 2;
                break;
            case Move.Memory:
                if (!memory || UsedMemory) return false;
                UsedMemory = true;
                Calm += 4;
                break;
            default: return false;
        }
        if (!Won && move != Move.Defend) Health = Mathf.Max(0, Health - Intent);
        Turn++;
        return true;
    }
}
