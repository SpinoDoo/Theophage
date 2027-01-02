using Godot;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

public partial class SkillButton : Button
{
    // Connections
    [Export] public SkillButton[] ConnectedSkills = Array.Empty<SkillButton>();

    [Export] public SkillDatas _data;
    private bool _unlocked = false;
    Mc player => Mc.Instance;
    public override void _Ready()
    {
        Pressed += OnPressed;
    }

    private void OnPressed()
    {
        if (player == null || _unlocked || _data == null || player.StatPoints <= 0) return;

 

        _unlocked = true;
        Apply();
        UnlockedSkill();
    }

    private void Apply()
    {
        

        player.Dmg += _data.Dmg;
        player.MaxHp += _data.MaxHp;
        player.Hp += _data.Hp;
        player.MaxSpeed += _data.Speed;
        player.CritBonus.Chance += _data.CritChance;
        player.CritBonus.Multiplier += _data.CritMultiplier;
        player.StatPoints--;
    }

    private void UnlockedSkill()
    {
        Color color = new Color(0.5f, 0.5f, 0.5f);
        this.Modulate = color;

    }

}
