using Godot;
using Godot.Collections;

public partial class Rifle : Gun
{
    [ExportGroup("Spread")]
    [Export] public float BaseSpread = 0.5f;
 [Export] public float MaxSpread = 3.0f;
 [Export] public float SpreadIncreasePerShot = 0.3f;
 [Export] public float SpreadDecreaseRate = 5.0f;

    private float _currentSpread = 0f;

    public override void _Ready()
    {
        base._Ready();
        Name = "Rifle";
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        float dt = (float)delta;
        _currentSpread = Mathf.Max(0, _currentSpread - SpreadDecreaseRate * dt);
    }

    protected override void PerformShot()
    {
        SpawnMuzzleFlash();
        ShootSound?.Play();

        for (int i = 0; i < AmmoPerShot; i++)
        {
            Vector3 direction = CalculateSpreadDirection();
            var hit = RaycastWithSpread(direction);
            ProcessHit(hit, direction);
        }

        _currentSpread = Mathf.Min(MaxSpread, _currentSpread + SpreadIncreasePerShot);
    }

    private Vector3 CalculateSpreadDirection()
    {
        Vector3 forward = -Camera.GlobalTransform.Basis.Z;
        float spreadRad = Mathf.DegToRad(_currentSpread);
        float angle = (float)GD.RandRange(0, Mathf.Tau);
        float distance = (float)GD.RandRange(0, spreadRad);

        Vector3 right = Camera.GlobalTransform.Basis.X;
        Vector3 up = Camera.GlobalTransform.Basis.Y;

        return (forward + right * Mathf.Cos(angle) * distance + up * Mathf.Sin(angle) * distance).Normalized();
    }

    private Dictionary RaycastWithSpread(Vector3 direction)
    {
        var spaceState = GetWorld3D().DirectSpaceState;
        var query = PhysicsRayQueryParameters3D.Create(Camera.GlobalPosition, Camera.GlobalPosition + direction * Range);
        query.CollideWithAreas = false;
        return (Dictionary)spaceState.IntersectRay(query);
    }

    private void ProcessHit(Dictionary hit, Vector3 direction)
    {
        if (hit.Count == 0) return;

        Vector3 hitPos = (Vector3)hit["position"];
        Vector3 hitNormal = (Vector3)hit["normal"];
        SpawnImpactEffect(hitPos, hitNormal);

        if (hit["collider"].AsGodotObject() is PhysicsBody3D body)
        {
            if (body.HasMethod("TakeDamage"))
            {
                body.Call("TakeDamage", Damage, hitPos, direction);
            }
            else if (body is RigidBody3D rigidBody)
            {
                rigidBody.ApplyImpulse(direction * Damage * 2, hitPos - body.GlobalPosition);
            }
        }
    }
}