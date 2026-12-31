using Godot;
using System;

public partial class WeaponPassives : Button
{
    [Export] public float ZoomSize = 8f;
    [Export] public float ZoomTime = 0.5f;

    private Label _info;
    private Control _skillTree;
    private Tween _tween;
    private bool _zoomedIn = false;

    public override void _Ready()
    {
        _info = GetNode<Label>("../Info");
        _skillTree = GetNode<Control>("../..");

        // Info label
        _info.TopLevel = true;
        _info.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _info.HorizontalAlignment = HorizontalAlignment.Center;
        _info.VerticalAlignment = VerticalAlignment.Center;
        _info.AddThemeFontSizeOverride("font_size", 28);
        _info.Modulate = Colors.Transparent;

        Pressed += OnPressed;
    }

    // Click
    private void OnPressed()
    {
        if (_zoomedIn)
        {
            ZoomOut();
        }
        else
        {
            ShowInfo(this);
            ZoomIn();
        }
    }

    private void ZoomIn()
    {
        _zoomedIn = true;
        _skillTree.SetProcess(false);
        ShowButtonText(false);

        // Zoom
        Vector2 screenCenter = GetViewportRect().Size / 2;
        Vector2 circleCenter = GetRect().GetCenter();
        Animate(screenCenter - circleCenter * ZoomSize, ZoomSize);

        // Text
        _info.Modulate = Colors.Transparent;
        _tween.Chain().TweenProperty(_info, "modulate", Colors.White, 0.2f);
    }

    private void ZoomOut()
    {
        _zoomedIn = false;

        Animate(GetViewportRect().Size / 2, 1f);
        _tween.TweenProperty(_info, "modulate", Colors.Transparent, 0.2f);

        // Reset
        _tween.Chain().TweenCallback(Callable.From(() =>
        {
            ShowButtonText(true);
            _skillTree.SetProcess(true);
        }));
    }

    private void Animate(Vector2 position, float size)
    {
        _tween?.Kill();
        _tween = CreateTween().SetParallel().SetTrans(Tween.TransitionType.Cubic);
        _tween.TweenProperty(_skillTree, "position", position, ZoomTime);
        _tween.TweenProperty(_skillTree, "scale", new Vector2(size, size), ZoomTime);
    }

    // Button text
    private void ShowButtonText(bool show)
    {
        string[] colors = { "font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color" };

        foreach (string color in colors)
        {
            if (show)
                RemoveThemeColorOverride(color);
            else
                AddThemeColorOverride(color, Colors.Transparent);
        }
    }

    private void ShowInfo(WeaponPassives passive)
    {

        _info.Text = passive.Text + "\n";

        Weapon weapon = Mc.Instance.GetNodeOrNull<Weapon>($"WeaponHolder/{passive.Name}");

        if (weapon == null)
        {
            _info.Text += "Weapon not found.";
            return;
        }
        foreach (var effect in weapon.Effects)
        {
            _info.Text += $"-{effect.Description}\n";
        }
    }
}
