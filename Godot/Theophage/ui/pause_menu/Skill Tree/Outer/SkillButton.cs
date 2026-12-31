using Godot;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

public partial class SkillButton : Button
{
    // The skills this one is connected to, set it in the Inspector
    [Export] public SkillButton[] ConnectedSkills = Array.Empty<SkillButton>();

    [Export] public SkillDatas _data;
    private bool _unlocked = false;

    public override void _Ready()
    {
        Pressed += OnPressed;
    }

    private void OnPressed()
    {
        if (_unlocked || _data == null) return;

 

        _unlocked = true;
        Apply();
        UnlockedSkill();
    }

    private void Apply()
    {
        Mc player = Mc.Instance;

        player.Dmg += _data.Dmg;
        player.MaxHp += _data.MaxHp;
        player.Hp += _data.Hp;
        player.MaxSpeed += _data.Speed;
        player.CritBonus.Chance += _data.CritChance;
        player.CritBonus.Multiplier += _data.CritMultiplier;
    }

    private void UnlockedSkill()
    {
        Color color = new Color(0.5f, 0.5f, 0.5f); // Gray color
        this.Modulate = color;

    }

}
