using Godot;
using System.Collections.Generic;

public partial class WeaponHolder : Node3D
{
    private static readonly StringName LightInput = "attack_light";
    private static readonly StringName HeavyInput = "attack_heavy";

    public static WeaponHolder Instance { get; private set; }

    // Slots
    public Weapon First { get; private set; }
    public Weapon Second { get; private set; }

    // Timing
    [ExportGroup("Timing")]
    [Export] public float LightStepTime = 0.25f;
    [Export] public float HeavyStepTime = 0.45f;
    [Export] public float EndingGap = 0.15f;
    [Export] public float EndingCooldown = 1f;
    [Export] public float Recovery = 0.15f;
    [Export] public float InputBuffer = 0.2f;

    [Export] public float Knockback = 5f;

    private float _cooldownTimer;
    private float _recoveryTimer;

    public bool CanAttack => _cooldownTimer <= 0 && _queue.Count == 0;
    public bool IsBusy => _queue.Count > 0 || _recoveryTimer > 0;

    // Combo
    private string _comboStep = "";

    // Buffer
    private char _bufferedInput;
    private float _bufferTimer;

    // Hit info
    private class HitInfo
    {
        public Area3D Area;
        public Vector3 Direction;
        public int Damage;
        public float Delay;
        public float Windup;
        public float WindupLeft;
        public bool Started;
        public float Step;
        public float Scale;
        public float SweetSpotRadius;
        public int SweetSpotDamage;
        public float Ratio;
    }

    // Queue
    private List<HitInfo> _queue = new();

    // Flash
    private const float FlashTime = 0.12f;
    private float _flashTimer;

    // Mouse
    private Vector3 _lastDirection = Vector3.Right;

    // Telegraph
    private MeshInstance3D _shownTelegraph;
    private MeshInstance3D _sweetSpot;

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
        First = GetChild<Weapon>(0);
        Second = GetChild<Weapon>(1);

        First.Position = Vector3.Zero;
        First.Scale = Vector3.One;
        Second.Position = Vector3.Zero;
        Second.Scale = Vector3.One;

        CreateSweetSpot();
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        _cooldownTimer -= dt;
        _recoveryTimer -= dt;
        _bufferTimer -= dt;

        ReadInput();
        TryAttack();
        UpdateQueue(dt);
        UpdateFlash(dt);
    }

    // Input

    private void ReadInput()
    {
        if (Input.IsActionJustPressed(LightInput))
        {
            _bufferedInput = 'L';
            _bufferTimer = InputBuffer;
        }
        else if (Input.IsActionJustPressed(HeavyInput))
        {
            _bufferedInput = 'H';
            _bufferTimer = InputBuffer;
        }
    }

    // Buffer
    private void TryAttack()
    {
        if (_bufferTimer > 0 && CanAttack)
        {
            _bufferTimer = 0;
            OnInput(_bufferedInput);
        }
    }

    // Combo

    private void OnInput(char input)
    {
        Vector3 direction = MouseDirection();

        if (_comboStep.Length == 0)
        {
            // First attack
            NormalAttack(First, input, direction);
        }
        else if (_comboStep.Length == 1)
        {
            // Second attack
            NormalAttack(Second, input, direction);
        }
        else
        {
            // Ending
            ComboEnding(direction);
        }
    }

    private void NormalAttack(Weapon weapon, char input, Vector3 direction)
    {
        if (input == 'L')
        {
            weapon.Light(this, direction);
            _cooldownTimer = LightStepTime;
        }
        else
        {
            weapon.Heavy(this, direction);
            _cooldownTimer = HeavyStepTime;
        }

        _comboStep += input;
    }

    private void ComboEnding(Vector3 direction)
    {
        char firstInput = _comboStep[0];
        char secondInput = _comboStep[1];

        if (First.EndingOrder <= Second.EndingOrder)
        {
            PlayEnding(First, firstInput, direction, true);
            Wait(EndingGap);
            PlayEnding(Second, secondInput, direction, false);
        }
        else
        {
            PlayEnding(Second, secondInput, direction, false);
            Wait(EndingGap);
            PlayEnding(First, firstInput, direction, true);
        }

        _comboStep = "";
        _cooldownTimer = EndingCooldown;
    }

    private void PlayEnding(Weapon weapon, char input, Vector3 direction, bool emphasized)
    {
        if (input == 'L')
            weapon.EndingL(this, direction, emphasized);
        else
            weapon.EndingH(this, direction, emphasized);
    }

    // Mouse

    public Vector3 MouseGroundPoint()
    {
        Camera3D camera = GetViewport().GetCamera3D();
        Vector2 mouse = GetViewport().GetMousePosition();

        Vector3 from = camera.ProjectRayOrigin(mouse);
        Vector3 rayDirection = camera.ProjectRayNormal(mouse);

        Plane ground = new Plane(Vector3.Up, GlobalPosition.Y);
        Vector3? point = ground.IntersectsRay(from, rayDirection);

        if (point == null)
            return GlobalPosition + _lastDirection;

        return point.Value;
    }

    private Vector3 MouseDirection()
    {
        Vector3 toMouse = MouseGroundPoint() - GlobalPosition;
        toMouse.Y = 0;

        if (toMouse.Length() > 0.01f)
            _lastDirection = toMouse.Normalized();

        return _lastDirection;
    }

    // Hit

    public void Hit(Area3D area, Vector3 direction, int damage,
                    float windup = 0.1f, float delay = 0f, float step = 0f, float scale = 1f,
                    float sweetSpotRadius = 0f, int sweetSpotDamage = 0, float ratio = 1f)
    {
        HitInfo hit = new HitInfo();
        hit.Area = area;
        hit.Direction = direction;
        hit.Damage = damage;
        hit.Windup = windup;
        hit.WindupLeft = windup;
        hit.Delay = delay;
        hit.Step = step;
        hit.Scale = scale;
        hit.SweetSpotRadius = sweetSpotRadius;
        hit.SweetSpotDamage = sweetSpotDamage;
        hit.Ratio = ratio;

        _queue.Add(hit);
    }

    // Wait
    public void Wait(float seconds)
    {
        HitInfo wait = new HitInfo();
        wait.Delay = seconds;

        _queue.Add(wait);
    }

    public void Lunge(Vector3 direction, float speed)
    {
        CharacterBody3D player = GetParent<CharacterBody3D>();
        player.Velocity = new Vector3(direction.X * speed, player.Velocity.Y, direction.Z * speed);
    }

    // Queue

    private void UpdateQueue(float dt)
    {
        if (_queue.Count == 0)
            return;

        HitInfo hit = _queue[0];

        // Delay
        if (hit.Delay > 0)
        {
            hit.Delay -= dt;
            return;
        }

        // Wait only
        if (hit.Area == null)
        {
            _queue.RemoveAt(0);
            return;
        }

        // Start
        if (!hit.Started)
        {
            hit.Started = true;
            StartHit(hit);
        }

        // Windup
        hit.WindupLeft -= dt;
        ShowWindup(hit);

        // Hit
        if (hit.WindupLeft <= 0)
        {
            Strike(hit);
            _queue.RemoveAt(0);
        }
    }

    private void StartHit(HitInfo hit)
    {
        // Rotation
        Weapon weapon = hit.Area.GetParent<Weapon>();
        float angle = Vector3.Right.SignedAngleTo(hit.Direction, Vector3.Up);
        weapon.Rotation = new Vector3(0, angle, 0);

        hit.Area.Scale = Vector3.One * hit.Scale;
        Lunge(hit.Direction, hit.Step);
        _flashTimer = 0;
    }

    private void Strike(HitInfo hit)
    {
        // Damage
        foreach (Node3D body in hit.Area.GetOverlappingBodies())
        {
            if (body is Enemys enemy)
                HitEnemy(hit, enemy);
        }

        // Flash
        ShowTelegraph(hit.Area, new Color(1, 1, 1, 0.8f));
        _flashTimer = FlashTime;

        // Recovery
        if (_comboStep.Length > 0)
            _recoveryTimer = _cooldownTimer;
        else
            _recoveryTimer = Recovery;
    }

    private void HitEnemy(HitInfo hit, Enemys enemy)
    {
        Weapon weapon = hit.Area.GetParent<Weapon>();

        // Distance
        Vector3 toEnemy = enemy.GlobalPosition - GlobalPosition;
        toEnemy.Y = 0;

        // Base damage
        int damage = hit.Damage;
        if (hit.SweetSpotRadius > 0 && toEnemy.Length() <= hit.SweetSpotRadius * hit.Scale)
            damage = hit.SweetSpotDamage;

        // Effects
        foreach (WeaponEffect effect in weapon.Effects)
            damage = effect.ModifyDamage(damage);

        // Player damage
        damage += Mathf.RoundToInt(Mc.Instance.Dmg * hit.Ratio);

        enemy.TakeDamage(damage);

        foreach (WeaponEffect effect in weapon.Effects)
            effect.OnHit(enemy, damage);

        enemy.ApplyKnockback(toEnemy.Normalized() * Knockback);
    }

    // Telegraph

    private void ShowWindup(HitInfo hit)
    {
        float progress = 1f - hit.WindupLeft / hit.Windup;
        ShowTelegraph(hit.Area, new Color(1, 0.15f, 0.15f, 0.6f * progress));

        // Sweet spot
        if (hit.SweetSpotRadius > 0)
        {
            float radius = hit.SweetSpotRadius * hit.Scale;
            _sweetSpot.Visible = true;
            _sweetSpot.Scale = new Vector3(radius, 1, radius);
            SetColor(_sweetSpot, new Color(1, 0.9f, 0.2f, 0.45f * progress));
        }
    }

    private void ShowTelegraph(Area3D area, Color color)
    {
        HideTelegraph();

        _shownTelegraph = area.GetNode<MeshInstance3D>("Telegraph");
        _shownTelegraph.Visible = true;
        SetColor(_shownTelegraph, color);
    }

    private void HideTelegraph()
    {
        if (_shownTelegraph != null)
            _shownTelegraph.Visible = false;

        _sweetSpot.Visible = false;
    }

    private void SetColor(MeshInstance3D mesh, Color color)
    {
        StandardMaterial3D material = (StandardMaterial3D)mesh.MaterialOverride;
        material.AlbedoColor = color;
    }

    // Flash
    private void UpdateFlash(float dt)
    {
        if (_flashTimer > 0)
        {
            _flashTimer -= dt;
            if (_flashTimer <= 0)
                HideTelegraph();
        }
    }

    // Sweet spot
    private void CreateSweetSpot()
    {
        CylinderMesh circle = new CylinderMesh();
        circle.TopRadius = 1;
        circle.BottomRadius = 1;
        circle.Height = 0.01f;

        _sweetSpot = Weapon.CreateFlatMesh("SweetSpot");
        _sweetSpot.Mesh = circle;
        _sweetSpot.Position = new Vector3(0, 0.07f, 0);

        AddChild(_sweetSpot);
    }
}
