using Godot;
using System;


[GlobalClass]
public partial class SkillDatas : Resource
{
    [Export] public int Dmg;
    [Export] public int MaxHp;
    [Export] public int Hp;
    [Export] public float Speed;
    [Export] public float CritChance;
    [Export] public float CritMultiplier;
}
