using Godot;
using System;

public partial class CharacterPreview : SubViewportContainer
{
    // Player model
    public override void _Ready()
    {
        if (Mc.Instance == null) return;

        MeshInstance3D model = Mc.Instance.GetNode<MeshInstance3D>("MeshInstance3D");
        GetNode<SubViewport>("SubViewport").AddChild(model.Duplicate());
    }
}
