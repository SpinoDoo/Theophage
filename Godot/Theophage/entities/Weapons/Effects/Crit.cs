using Godot;
using System;

public partial class Crit : WeaponEffect
{
    public float Chance = 0.2f;       // 20% esély
    public float Multiplier = 2f;     // dupla sebzés

    public override string Description =>
        $"Crit: {Mathf.RoundToInt(Chance * 100)}% ({Multiplier}x)";

    private int _misses = 0;

    public override int ModifyDamage(int damage)
    {
        bool guaranteed = _misses + 1 >= 2f / Chance;

        if (GD.Randf() < Chance || guaranteed)
        {
            _misses = 0;
            return Mathf.RoundToInt(damage * Multiplier);
        }

        _misses++;
        return damage;
    }
}
