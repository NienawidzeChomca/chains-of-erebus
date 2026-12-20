using Godot;
using System;

public partial class TestGun : Node2D
{
	// To do: make bullets disappear
	// Change bullets
	[Export] private PackedScene _bulletScene;
	private Marker2D _muzzle;
	private Node _parent;
	[Export] private float _maxSpreadDeg = 0f;
	[Export] private int bulletAmount = 1;
	[Export] private bool _randomSpread = true;
	[Export] private bool _isAuto = false;
	[Export] private double _maxCooldown = 0.1;
	private double _curCooldown = 0;

	public override void _Ready()
	{
		_muzzle = GetNode<Marker2D>("Muzzle");
		_parent = GetTree().GetFirstNodeInGroup("level");
	}

	public override void _Process(double delta)
	{
		_curCooldown = Math.Max(0, _curCooldown - delta);
		LookAt(GetGlobalMousePosition());
		RotationDegrees = Mathf.Wrap(RotationDegrees, 0, 360);

		bool wantsToShoot = _isAuto
			? Input.IsActionPressed("attack_main")
			: Input.IsActionJustPressed("attack_main");

		if (wantsToShoot && _curCooldown == 0)
		{
			Shoot();
			_curCooldown = _maxCooldown;
		}
	}

	private void Shoot()
	{
		for (int i = 0; i < bulletAmount; i++)
		{
			Node2D bulletInstance = _bulletScene.Instantiate<Node2D>();
			_parent.AddChild(bulletInstance);
			bulletInstance.GlobalPosition = _muzzle.GlobalPosition;

			if (bulletAmount <= 1 || _randomSpread)
				bulletInstance.GlobalRotation = GlobalRotation + Mathf.DegToRad((float)GD.RandRange(-_maxSpreadDeg, _maxSpreadDeg));
			else
			{
				float w = (float)i / (bulletAmount - 1);
				float spreadDeg = Mathf.Lerp(-_maxSpreadDeg, _maxSpreadDeg, w);
				bulletInstance.GlobalRotation = GlobalRotation + Mathf.DegToRad(spreadDeg);
			}
		}
	}
}