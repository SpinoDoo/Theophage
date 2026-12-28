using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
    // Called when the node enters the scene tree for the first time.
    private static readonly StringName pause = "Pause";




    private Control _settings;
    private Button _settingsButton;
    private Control _skillTree;
    private Button _skillTreeButton;
    private Control _map;
    private Button _mapButton;

    public override void _Ready()
	{
        this.Visible = false;
        _settings = GetNode<Control>("SettingsTab");
        _skillTree = GetNode<Control>("SkillTree");
        _map = GetNode<Control>("Mapp");

        _settingsButton = GetNode<Button>("TabBar/SettingsButton");
        _skillTreeButton = GetNode<Button>("TabBar/SkillTreeButton");
        _mapButton = GetNode<Button>("TabBar/MapButton");

        VisibleTab(_skillTree);


        _settingsButton.Pressed += _on_SettingsButton_pressed;
        _skillTreeButton.Pressed += _on_SkillTreeButton_pressed;
        _mapButton.Pressed += _on_MapButton_pressed;

    }



    
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(pause))
        {
            PausedToggled();
        }
    }

    private void PausedToggled()
    {
        GetTree().Paused = !GetTree().Paused;
        if (GetTree().Paused)
        {
            this.Visible = true;

        }
        else
        {
            this.Visible = false;
        }
    }

    private void _on_SettingsButton_pressed()
    {

        VisibleTab(_settings);
    }

    private void _on_SkillTreeButton_pressed()
    {
        VisibleTab(_skillTree);
    }

    private void _on_MapButton_pressed()
    {
        VisibleTab(_map);
    }

    private void VisibleTab(Control tab)
    {
        
        _settings.Visible = (tab == _settings);
        _skillTree.Visible = (tab == _skillTree);
        _map.Visible = (tab == _map);
    }

}
