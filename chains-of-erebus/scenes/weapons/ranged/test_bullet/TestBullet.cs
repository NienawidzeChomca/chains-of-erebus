using Godot;

public partial class TestBullet : Node2D, IBullet
{
	public float Speed {get; set;} = 300;
	public float MaxDistance {get; set;} = 1000;

	public override void _Process(double delta)
	{
		if(MaxDistance <= 0)
			QueueFree();
		Position += Transform.X * Speed * (float)delta;
		MaxDistance -= Speed * (float)delta;
	}
}
