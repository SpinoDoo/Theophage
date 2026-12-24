using Godot;
using System;

public partial class SkillTree : Control
{
    private static readonly StringName _zoom_in = "zoom_in";
    private static readonly StringName _zoom_out = "zoom_out";

    private Control _innerLayout;
    private Control _middleLayout;
    private Control _outerLayout;

    [Export] public float ZoomTime = 0.25f;
    private Tween _tween;

    private int index = 0;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        _innerLayout = GetNode<Control>("InnerLayout");
        _middleLayout = GetNode<Control>("MiddleLayout");
        _outerLayout = GetNode<Control>("OuterLayout");

        ShowLayer(index);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if (!IsVisibleInTree()) return;

        if (Input.IsActionJustPressed(_zoom_in) && index > 0)
        {
            index--;
            ShowLayer(index);
        }
        else if (Input.IsActionJustPressed(_zoom_out) && index < GetChildCount() - 1)
        {
            index++;
            ShowLayer(index);
        }
    }


    private void ShowLayer(int layerIndex)
    {
        if(layerIndex < 0 || layerIndex >= GetChildCount())
            return;

        _tween?.Kill();
        _tween = CreateTween().SetParallel();

        if(layerIndex == 0)
        {
            AnimateLayer(_innerLayout, 1f, 1f, true);
            AnimateLayer(_middleLayout, 1.6f, 0f, false);
            AnimateLayer(_outerLayout, 2.5f, 0f, false);
        }
        else if(layerIndex == 1)
        {
            AnimateLayer(_innerLayout, 0.6f, 0.5f, false);
            AnimateLayer(_middleLayout, 1f, 1f, true);
            AnimateLayer(_outerLayout, 1.6f, 0f, false);
        }
        else if (layerIndex == 2)
        {
            AnimateLayer(_innerLayout, 0.35f, 0.5f, false);
            AnimateLayer(_middleLayout, 0.6f, 0.5f, false);
            AnimateLayer(_outerLayout, 1f, 1f, true);
        }
    }

    // Only the current layer is clickable, the others are just visible in the background
    private void AnimateLayer(Control layer, float size, float visibility, bool clickable)
    {
        _tween.TweenProperty(layer, "scale", new Vector2(size, size), ZoomTime);
        _tween.TweenProperty(layer, "modulate:a", visibility, ZoomTime);

        if (clickable)
        {
            layer.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Inherited;
            layer.FocusBehaviorRecursive = FocusBehaviorRecursiveEnum.Inherited;
        }
        else
        {
            layer.MouseBehaviorRecursive = MouseBehaviorRecursiveEnum.Disabled;
            layer.FocusBehaviorRecursive = FocusBehaviorRecursiveEnum.Disabled;
        }
    }
}
