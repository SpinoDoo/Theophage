using Godot;
using System;

public partial class OuterLayout : Control
{
    [Export] public Color LineColor = new Color(1, 1, 1, 0.3f);
    [Export] public float LineWidth = 2f;

    // The lines follow the buttons, so the buttons can be moved freely in the editor
    public override void _Draw()
    {
        foreach (Node child in GetChildren())
        {
            if (child is not SkillButton skill) continue;

            foreach (SkillButton connected in skill.ConnectedSkills)
            {
                if (connected == null) continue;

                DrawLine(skill.GetRect().GetCenter(), connected.GetRect().GetCenter(), LineColor, LineWidth);
            }
        }
    }
}
