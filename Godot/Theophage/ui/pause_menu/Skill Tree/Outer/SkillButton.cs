using Godot;
using System;

public partial class SkillButton : Button
{
    // The skills this one is connected to, set it in the Inspector
    [Export] public SkillButton[] ConnectedSkills = Array.Empty<SkillButton>();
}
