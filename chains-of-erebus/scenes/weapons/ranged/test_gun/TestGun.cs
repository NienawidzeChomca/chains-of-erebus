using Godot;
using System;

public partial class TestGun : Node2D
{
	private PackedScene _bulletScene = GD.Load<PackedScene>("res://scenes/weapons/ranged/test_bullet/test_bullet.tscn");
	private Marker2D _muzzle;
	private Node _parent;

	public override void _Ready()
	{
		_muzzle = GetNode<Marker2D>("Muzzle");
		_parent = GetTree().GetFirstNodeInGroup("level");
	}

	public override void _Process(double delta)
	{
		LookAt(GetGlobalMousePosition());
		RotationDegrees = Mathf.Wrap(RotationDegrees, 0, 360);

		if (Input.IsActionJustPressed("attack_main"))
		{
			Node2D bulletInstance = _bulletScene.Instantiate<Node2D>();
			_parent.AddChild(bulletInstance);
			bulletInstance.GlobalPosition = _muzzle.GlobalPosition;
			bulletInstance.Rotation = Rotation;
		}
	}
}
