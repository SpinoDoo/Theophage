using Godot;
using System;

public partial class CharacterPreview : SubViewportContainer
{
    // Copies the player's model, so if the model changes in player.tscn it changes here too
    public override void _Ready()
    {
        if (Mc.Instance == null) return;

        MeshInstance3D model = Mc.Instance.GetNode<MeshInstance3D>("MeshInstance3D");
        GetNode<SubViewport>("SubViewport").AddChild(model.Duplicate());
    }
}
