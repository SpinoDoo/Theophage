using Godot;
using System;

public partial class Crit : WeaponEffect
{
    public float Chance = 0f;       // 20% esély
    public float Multiplier = 0f;     // dupla sebzés

    public float TotalMultiplier => Multiplier + Mc.Instance.CritBonus.Multiplier;
    public float TotalChance => Chance + Mc.Instance.CritBonus.Chance;

    public override string Description =>
        $"Crit: {Mathf.RoundToInt(TotalChance * 100)}% ({TotalMultiplier}x)";

    private int _misses = 0;

    public override int ModifyDamage(int damage)
    {
        bool guaranteed = _misses + 1 >= 2f / TotalChance;

        if (GD.Randf() < TotalChance || guaranteed)
        {
            _misses = 0;
            return Mathf.RoundToInt(damage * TotalMultiplier);
        }

        _misses++;
        return damage;
    }
}
