using Godot;
using System;

public partial class TrainingDummy : Enemy
{
	[Export] private float respawnTime = 3.0f;

	private Vector2 spawnPosition;

	public override void _Ready()
	{
		base._Ready();

		spawnPosition = GlobalPosition;
	}

	protected override async void Die()
	{
		GD.Print($"Training dummy {name} got killed");

		Hide();
		hurtbox.SetDeferred(Area2D.PropertyName.Monitorable, false);

		await ToSignal(GetTree().CreateTimer(respawnTime), "timeout");

		Respawn();
	}

	private void Respawn()
	{
		GlobalPosition = spawnPosition;
		hp = maxHp;

		hurtbox.SetDeferred(Area2D.PropertyName.Monitorable, true);
		Show();

		GD.Print($"Training dummy {name} respawned");
	}
}
