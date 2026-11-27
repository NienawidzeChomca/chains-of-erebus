using Godot;
using System;

public partial class Enemy : Node2D
{
	[Export] private string _name = "";
	[Export] private int _damage = 10;
	[Export] private int _maxHp = 100;
	[Export] private float _movementSpeed = 0.0f;

	[Export] private float _respawnTime = 3.0f;

	private bool _isDead = false;
	private Vector2 _spawnPosition;
	private CollisionShape2D _collisionShape2D;
	
	private int _hp;

	public override void _Ready()
	{
		_collisionShape2D = GetNode<CollisionShape2D>("CollisionShape2D");
		_spawnPosition = GlobalPosition;
		_hp = _maxHp;
	}

	public void TakeDamage(int amount)
	{
		if (amount <= 0 || _hp <= 0 || _isDead) return;

		_hp = Math.Max(0, _hp - amount);

		GD.Print($"Enemy {_name} took {amount} damage. Hp: {_hp}");

		if(_hp == 0) Die();
	}

	private async void Die()
	{
		_isDead = true;
		GD.Print($"Enemy {_name} got killed");
		
		Hide();
		_collisionShape2D.SetDeferred("disabled", true);
		
		await ToSignal(GetTree().CreateTimer(_respawnTime), "timeout");

		Respawn();
	}

	private void Respawn()
	{
		GlobalPosition = _spawnPosition;
		_hp = _maxHp;
		_isDead = false;
		
		_collisionShape2D.SetDeferred("disabled", false);
		Show();
		
		GD.Print($"Enemy {_name} respawned");
	}
}
