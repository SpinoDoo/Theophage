using Godot;
using System;

public partial class MiddleLayout : Control
{
	// Called when the node enters the scene tree for the first time.
	private Button _dagger;
	private Button _clockOnChain;
	private Button _sword;
	private Button _warhammer;
	private Button _spear;
	private Button _Bow;
	private Button _familiar;
	private Button _staff;
	private Button _shield;
	private Button _summon;



    public override void _Ready()
	{
        _dagger = GetNode<Button>("Dagger");
        _clockOnChain = GetNode<Button>("ClockOnChain");
        _sword = GetNode<Button>("Sword");
        _warhammer = GetNode<Button>("Warhammer");
		_spear = GetNode<Button>("Spear");
        _Bow = GetNode<Button>("Bow");
        _familiar = GetNode<Button>("Familiar");
        _staff = GetNode<Button>("Staff");
        _shield = GetNode<Button>("Shield");
        _summon = GetNode<Button>("Summon");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if (!IsVisibleInTree()) return;

        _dagger.Text = "Dagger";
		_clockOnChain.Text = "Clock On Chain";
        _sword.Text = "Sword";
        _warhammer.Text = "Warhammer";
        _spear.Text = "Spear";
        _Bow.Text = "Bow";
        _familiar.Text = "Familiar";
        _staff.Text = "Staff";
        _shield.Text = "Shield";
        _summon.Text = "Summon";

    }
}
