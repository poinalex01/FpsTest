using Godot;

public partial class Target : RigidBody3D
{
    [Export] public int MaxHealth = 100;
    [Export] public PackedScene DestroyEffectScene;

    private int _currentHealth;
    private bool _isDestroyed = false;

    public override void _Ready()
    {
        _currentHealth = MaxHealth;
    }

    public void TakeDamage(int damage, Vector3 hitPosition, Vector3 hitDirection)
    {
        if (_isDestroyed) return;

        _currentHealth -= damage;
        GD.Print($"Target hit! Health: {_currentHealth}");

        if (_currentHealth <= 0)
        {
            Destroy();
        }
        else
        {
            ApplyImpulse(hitDirection * damage * 0.5f, hitPosition - GlobalPosition);
        }
    }

    private void Destroy()
    {
        _isDestroyed = true;
        if (DestroyEffectScene != null)
        {
            var effect = DestroyEffectScene.Instantiate<Node3D>();
            GetTree().Root.AddChild(effect);
            effect.GlobalPosition = GlobalPosition;
        }
        QueueFree();
    }
}