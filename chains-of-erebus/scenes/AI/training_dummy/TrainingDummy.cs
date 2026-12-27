using Godot;
using System;

public partial class TrainingDummy : Enemy
{
	[Export] private float _respawnTime = 3.0f;

	private Vector2 _spawnPosition;

	public override void _Ready()
	{
		base._Ready();

		_spawnPosition = GlobalPosition;
	}

	protected override async void Die()
	{
		GD.Print($"Training dummy {_name} got killed");

		Hide();
		_hurtbox.SetDeferred(Area2D.PropertyName.Monitorable, false);

		await ToSignal(GetTree().CreateTimer(_respawnTime), "timeout");

		Respawn();
	}

	private void Respawn()
	{
		GlobalPosition = _spawnPosition;
		_hp = _maxHp;

		_hurtbox.SetDeferred(Area2D.PropertyName.Monitorable, true);
		Show();

		GD.Print($"Training dummy {_name} respawned");
	}
}
