using Godot;

public partial class Player : CharacterBody3D
{
    [ExportGroup("Movement")]
    [Export] public float WalkSpeed = 5.0f;
    [Export] public float SprintSpeed = 9.0f;
    [Export] public float Acceleration = 20.0f;
    [Export] public float Deceleration = 15.0f;
    [Export] public float Gravity = 30.0f;
    [Export] public float JumpVelocity = 7.5f;

    [ExportGroup("Double Jump")]
    [Export] public int MaxJumps = 2;
    private int _jumpCount = 0;
    private bool _wasOnFloor = false;

    [ExportGroup("Dash")]
    [Export] public float DashSpeed = 20.0f;
    [Export] public float DashDuration = 0.15f;
    [Export] public float DashCooldown = 1.0f;
    private bool _isDashing = false;
    private float _dashTimer = 0.0f;
    private float _dashCooldownTimer = 0.0f;
    private Vector3 _dashDirection = Vector3.Zero;

    [ExportGroup("Mouse Look")]
    [Export] public float MouseSensitivity = 0.003f;
    [Export] public float MinPitch = -1.4f;
    [Export] public float MaxPitch = 1.4f;
    private float _pitch = 0.0f;
    private Camera3D _camera;

    [ExportGroup("Weapon")]
    [Export] public Node3D WeaponHolder;

    private Rifle _currentWeapon;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Camera3D");
        _currentWeapon = GetNodeOrNull<Rifle>("Camera3D/Rifle");
        if (_currentWeapon != null)
        {
            _currentWeapon.Camera = _camera;
        }
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);
            _pitch = Mathf.Clamp(_pitch - mouseMotion.Relative.Y * MouseSensitivity, MinPitch, MaxPitch);
            _camera.RotationDegrees = new Vector3(Mathf.RadToDeg(_pitch), RotationDegrees.Y, 0);
        }

        if (@event.IsActionPressed("jump"))
        {
            HandleJump();
        }

        if (@event.IsActionPressed("dash"))
        {
            HandleDash();
        }

        if (@event.IsActionPressed("shoot"))
        {
            _currentWeapon?.TryShoot();
        }

        if (@event.IsActionPressed("reload"))
        {
            _currentWeapon?.StartReload();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        HandleDashTimer(dt);
        HandleCoyoteTime();

        if (!_isDashing)
        {
            HandleMovement(dt);
            ApplyGravity(dt);
        }

        MoveAndSlide();
        UpdateJumpState();
    }

    private void HandleMovement(float delta)
    {
        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

        bool isSprinting = Input.IsActionPressed("sprint");
        float targetSpeed = isSprinting ? SprintSpeed : WalkSpeed;

        if (direction != Vector3.Zero)
        {
            Velocity = Velocity.Lerp(direction * targetSpeed, Acceleration * delta);
        }
        else
        {
            Velocity = Velocity.Lerp(new Vector3(0, Velocity.Y, 0), Deceleration * delta);
        }
    }

    private void ApplyGravity(float delta)
    {
        if (!IsOnFloor())
        {
            Velocity -= new Vector3(0, Gravity * delta, 0);
        }
        else if (Velocity.Y < 0)
        {
            Velocity = new Vector3(Velocity.X, 0, Velocity.Z);
        }
    }

    private void HandleJump()
    {
        if (IsOnFloor())
        {
            Velocity = new Vector3(Velocity.X, JumpVelocity, Velocity.Z);
            _jumpCount = 1;
        }
        else if (_jumpCount < MaxJumps)
        {
            Velocity = new Vector3(Velocity.X, JumpVelocity, Velocity.Z);
            _jumpCount++;
        }
    }

    private void UpdateJumpState()
    {
        if (IsOnFloor() && !_wasOnFloor)
        {
            _jumpCount = 0;
        }
        _wasOnFloor = IsOnFloor();
    }

    private void HandleDash()
    {
        if (_dashCooldownTimer > 0 || _isDashing)
            return;

        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        if (inputDir == Vector2.Zero)
            return;

        _dashDirection = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
        _isDashing = true;
        _dashTimer = DashDuration;
        _dashCooldownTimer = DashCooldown;
    }

    private void HandleDashTimer(float delta)
    {
        if (_isDashing)
        {
            Velocity = _dashDirection * DashSpeed;
            _dashTimer -= delta;
            if (_dashTimer <= 0)
            {
                _isDashing = false;
            }
        }

        if (_dashCooldownTimer > 0)
        {
            _dashCooldownTimer -= delta;
        }
    }

    private void HandleCoyoteTime()
    {
    }
}