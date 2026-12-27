using Godot;
using System;

public partial class Gun : Node2D
{
	private Marker2D _muzzle;
	private Node _parent;


	[Export] private int _damage = 0;
	[ExportGroup("Projectile")]
	[Export] private PackedScene _bulletScene;
	[Export] private int _bulletAmount = 1;
	[Export] private int _maxDistance = 300;
	[Export] private int _minSpeed = 300;
	[Export] private int _maxSpeed = 300;


	[ExportGroup("Spread")]
	[Export] private bool _randomSpread = true;
	// Bullets spread by x degrees into both sides, _maxSpreadDeg is max rotation from the 0deg into both sides
	[Export] private float _maxSpreadDeg = 0f;


	[ExportGroup("FireRate")]
	[Export] private bool _isAuto = false;
	[Export] private double _maxCooldown = 0.1;
	[Export] private int _burstCount = 1;
	[Export] private double _burstCooldown = 0.05;

	private double _curCooldown = 0;


	[ExportGroup("FrontBullets")]
	// Middle bullet gets swapped for x ammount of bullets going forward at the perfect angle
	// If bullet amount is divisible by 2 it adds additional bullets on top
	[Export] private int _frontBullets = 0;
	// Only works if _frontBullets is above 0 - it is a max length from muzzle that a gun will spawn bullets on
	// The bullets are spread evenly on the 2x the length  
	[Export] private int _maxSpan = 0;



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
			_curCooldown = _maxCooldown;
			Shoot();
		}
	}

	private Node2D InstantiateBullet()
	{
		Node2D bulletInstance = _bulletScene.Instantiate<Node2D>();
		_parent.AddChild(bulletInstance);
		bulletInstance.GlobalPosition = _muzzle.GlobalPosition;
		bulletInstance.GlobalRotation = GlobalRotation;

		if(bulletInstance is IBullet bullet){
			bullet.Damage = _damage;
			bullet.MaxDistance = _maxDistance;
			bullet.Speed = GD.RandRange(_minSpeed, _maxSpeed);
		}

		return bulletInstance;
	}

	private async void Shoot()
	{
		for(int j = 0; j < _burstCount; j++){
			for (int i = 0; i < _bulletAmount; i++)
			{
				if(_frontBullets > 0 && _bulletAmount % 2 == 1 && i == _bulletAmount / 2)
					continue;

				Node2D bulletInstance = InstantiateBullet();

				if(_bulletAmount == 1 && !_randomSpread)
					continue;

				else if (_randomSpread)
					bulletInstance.GlobalRotation = GlobalRotation + Mathf.DegToRad((float)GD.RandRange(-_maxSpreadDeg, _maxSpreadDeg));
				else
				{
					float w = (float)i / (_bulletAmount - 1);
					float spreadDeg = Mathf.Lerp(-_maxSpreadDeg, _maxSpreadDeg, w);
					bulletInstance.GlobalRotation = GlobalRotation + Mathf.DegToRad(spreadDeg);
				}
			}

			if (_frontBullets > 0)
			{
				if(_frontBullets == 1)
					InstantiateBullet();

				else
				{
					for(int i = 0; i < _frontBullets; i++)
					{
						Node2D bulletInstance = InstantiateBullet();

						float w = (float)i / (_frontBullets - 1);
						float spreadDist = Mathf.Lerp(-_maxSpan, _maxSpan, w);

						Vector2 dir = _muzzle.GlobalTransform.Y.Normalized();
						bulletInstance.GlobalPosition = _muzzle.GlobalPosition + dir * spreadDist;
					}
				}
			}

			if(j < _burstCount - 1 && _burstCooldown > 0)
				await ToSignal(GetTree().CreateTimer(_burstCooldown), SceneTreeTimer.SignalName.Timeout);
		}
	}
}