using Godot;
using Godot.Collections;

public abstract partial class Gun : Node3D
{
    [ExportGroup("Stats")]
    [Export] public float Damage = 25f;
    [Export] public float FireRate = 0.1f;
    [Export] public float Range = 100f;
    [Export] public int AmmoPerShot = 1;
    [Export] public int MagazineSize = 30;
    [Export] public float ReloadTime = 2.0f;

    [ExportGroup("Visuals")]
    [Export] public PackedScene MuzzleFlashScene;
    [Export] public PackedScene ImpactEffectScene;
    [Export] public AudioStreamPlayer3D ShootSound;
    [Export] public AudioStreamPlayer3D ReloadSound;

    [ExportGroup("References")]
    [Export] public Node3D MuzzlePoint;
    [Export] public Camera3D Camera;

    protected int _currentAmmo;
    protected float _fireTimer = 0f;
    protected bool _isReloading = false;
    protected float _reloadTimer = 0f;

    public int CurrentAmmo => _currentAmmo;
    public int MagazineSizeProp => MagazineSize;
    public bool IsReloading => _isReloading;

    public override void _Ready()
    {
        _currentAmmo = MagazineSize;
        if (Camera == null)
            Camera = GetViewport().GetCamera3D();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _fireTimer -= dt;

        if (_isReloading)
        {
            _reloadTimer -= dt;
            if (_reloadTimer <= 0)
            {
                FinishReload();
            }
        }
    }

    public virtual bool TryShoot()
    {
        if (_isReloading || _fireTimer > 0 || _currentAmmo < AmmoPerShot)
            return false;

        _fireTimer = FireRate;
        _currentAmmo -= AmmoPerShot;
        PerformShot();
        return true;
    }

    protected abstract void PerformShot();

    protected void SpawnMuzzleFlash()
    {
        if (MuzzleFlashScene != null && MuzzlePoint != null)
        {
            var flash = MuzzleFlashScene.Instantiate<Node3D>();
            MuzzlePoint.AddChild(flash);
            flash.GlobalPosition = MuzzlePoint.GlobalPosition;
            flash.GlobalRotation = MuzzlePoint.GlobalRotation;
        }
    }

    protected void SpawnImpactEffect(Vector3 position, Vector3 normal)
    {
        if (ImpactEffectScene != null)
        {
            var impact = ImpactEffectScene.Instantiate<Node3D>();
            GetTree().Root.AddChild(impact);
            impact.GlobalPosition = position;
            impact.LookAt(position + normal, Vector3.Up);
        }
    }

    public virtual void StartReload()
    {
        if (_isReloading || _currentAmmo == MagazineSize)
            return;

        _isReloading = true;
        _reloadTimer = ReloadTime;
        ReloadSound?.Play();
    }

    protected virtual void FinishReload()
    {
        _currentAmmo = MagazineSize;
        _isReloading = false;
    }

    protected Dictionary RaycastFromCamera()
    {
        if (Camera == null) return new Dictionary();

        var spaceState = GetWorld3D().DirectSpaceState;
        var query = PhysicsRayQueryParameters3D.Create(Camera.GlobalPosition, Camera.GlobalPosition + Camera.GlobalTransform.Basis.Z * -Range);
        query.CollideWithAreas = false;
        query.HitFromInside = true;
        return (Dictionary)spaceState.IntersectRay(query);
    }
}