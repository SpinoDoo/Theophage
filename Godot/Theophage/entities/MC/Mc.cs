using Godot;
using System;
using System.Collections.Generic;
public partial class Mc : CharacterBody3D
{
    // Input
    private static readonly StringName MoveLeft = "move_left";
    private static readonly StringName MoveRight = "move_right";
    private static readonly StringName MoveUp = "move_up";
    private static readonly StringName MoveDown = "move_down";
    private static readonly StringName BlinkInput = "rolling";

    public static readonly StringName PlayerGroup = "player";

    public static Mc Instance { get; private set; }

    // Movement
    [ExportGroup("Movement")]
    [Export] public float MaxSpeed = 6f;
    [Export] public float Acceleration = 30f;
    [Export] public float Friction = 24f;
    [Export] public float AttackFriction = 60f;

    // Blink
    [ExportGroup("Blink")]
    [Export] public float BlinkDistance = 3.6f;
    [Export] public float BlinkCooldown = 1f;
    [Export] public bool BlinkStopsAtObstacles = true;

    // Lvl
    [ExportGroup("Level")]
    [Export] public int Level = 1;
    [Export] public int Experience = 0;
    [Export] public int BaseCost = 10;
    [Export] public int step = 5;
    public int ExperienceToNextLevel => BaseCost + step * (Level - 1);
    [Export] public int StatPoints = 0;

    [ExportGroup("Stats")]
    [Export] public int MaxHp = 100;
    public int Hp { get; set; }
    [Export] public int Dmg = 1;



    public List<string> AbsorbedFata = new();

    // Effects

    public Crit CritBonus = new();


    private float _blinkCooldownLeft;
    private Vector3 _facingDirection = Vector3.Right;

    public bool CanBlink => _blinkCooldownLeft <= 0f;
    public Vector3 FacingDirection => _facingDirection;

    // Lifecycle
    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _ExitTree()
    {
        if (Instance == this)
            Instance = null;
    }

    public override void _Ready()
    {
        AddToGroup(PlayerGroup);
        Hp = MaxHp;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        Vector3 velocity = Velocity;

        // Input
        Vector2 input = Input.GetVector(MoveLeft, MoveRight, MoveUp, MoveDown);
        Vector3 inputDirection = new Vector3(input.X, 0, input.Y);
        if (inputDirection != Vector3.Zero)
            _facingDirection = inputDirection.Normalized();

        // Blink
        if (_blinkCooldownLeft > 0f)
            _blinkCooldownLeft -= dt;

        if (CanBlink && Input.IsActionJustPressed(BlinkInput))
            Blink();

        // Movement
        bool busy = WeaponHolder.Instance != null && WeaponHolder.Instance.IsBusy;

        Vector3 target = busy ? Vector3.Zero : inputDirection * MaxSpeed;
        float rate = busy ? AttackFriction : inputDirection != Vector3.Zero ? Acceleration : Friction;


        velocity = velocity.MoveToward(target, rate * dt);

        Velocity = velocity;
        MoveAndSlide();
    }

    // Blink
    private void Blink()
    {
        Vector3 offset = _facingDirection * BlinkDistance;

        if (BlinkStopsAtObstacles)
        {
            KinematicCollision3D hit = MoveAndCollide(offset, testOnly: true);

            
            if (hit != null)
                offset = hit.GetTravel();
        }

        GlobalPosition += offset;
        _blinkCooldownLeft = BlinkCooldown;
    }

    public void GainExperience(int amount)
    {
        Experience += amount;
        while(Experience >= ExperienceToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Experience -= ExperienceToNextLevel;
        Level++;
        StatPoints++;
        GD.Print($"Level Up! New Level: {Level}");

    }
}
