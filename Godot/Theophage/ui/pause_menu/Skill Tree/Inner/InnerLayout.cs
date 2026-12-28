using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class InnerLayout : Control
{
	// Called when the node enters the scene tree for the first time.
	private Label _hpLabel;
	private Label _strengthLabel;
	private Label _speed;
	private Label _xp;
	private Label _level;
	private Label _absorbedFata;
    public override void _Ready()
	{
		_hpLabel = GetNode<Label>("Hp");
        _strengthLabel = GetNode<Label>("Strength");
		_speed = GetNode<Label>("Speed");
        _xp = GetNode<Label>("Xp");
        _level = GetNode<Label>("Level");
        _absorbedFata = GetNode<Label>("AbsorbedFata");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(!IsVisibleInTree()) return;

		_hpLabel.Text = $"Hp: {Mc.Instance.Hp}/{Mc.Instance.MaxHp}";
        _strengthLabel.Text = $"Strength: {Mc.Instance.Dmg}";
        _speed.Text = $"Speed: {Mc.Instance.MaxSpeed}";
        _xp.Text = $"Xp: {Mc.Instance.Experience} / {Mc.Instance.ExperienceToNextLevel}";
        _level.Text = $"Level: {Mc.Instance.Level}";
		 string absorbedFataList = Mc.Instance.AbsorbedFata.Count != 0 ? string.Join(", ", Mc.Instance.AbsorbedFata) : "None yet";
        _absorbedFata.Text = $"AbsorbedFata: {absorbedFataList}";
    }
}
