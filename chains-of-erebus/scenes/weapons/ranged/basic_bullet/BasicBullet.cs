using Godot;

public partial class BasicBullet : Node2D, IBullet
{
	public float Speed {get; set;} = 300;
	public float MaxDistance {get; set;} = 300;
	public int Damage {get; set;} = 0;
	public Area2D _hitbox;


    public override void _Ready()
    {
		_hitbox = GetNode<Area2D>("Hitbox");
        _hitbox.AreaEntered += OnAreaHitboxEntered;
		_hitbox.BodyEntered += OnBodyHitboxEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
		if(MaxDistance <= 0)
			QueueFree();
		Position += Transform.X * Speed * (float)delta;
		MaxDistance -= Speed * (float)delta;
	}


	public void OnAreaHitboxEntered(Area2D area)
	{
		if(area.GetCollisionLayerValue(4))
			CollideWithEnemy(area);
	}

	protected void CollideWithEnemy(Area2D area)
	{
		if(area.GetParent() is Enemy enemy && Damage > 0)
			enemy.TakeDamage(Damage);

		QueueFree();
	}

	public void OnBodyHitboxEntered(Node2D body)
	{
		if(!(body is StaticBody2D))
			return;
			
		if(body is CollisionObject2D col && col.GetCollisionLayerValue(1))
			CollideWithWall(body);
	}

	protected void CollideWithWall(Node2D body)
	{
		QueueFree();
	}
}
