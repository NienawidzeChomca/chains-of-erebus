using Godot;
using System;

// Base class for all enemies, when creating an enemy class always use this class somewhere in inheritance tree
// If impossible then change the class to make it possible
public partial class Enemy : CharacterBody2D
{
	[Export] protected string _name = "";
	[Export] protected int _damage = 10;
	[Export] protected int _maxHp = 100;
	[Export] protected float _movementSpeed = 0.0f;
	protected CollisionShape2D _collisionShape2D;
	public bool IsDead => _hp <= 0;
	protected int _hp;

	public override void _Ready()
	{
		_collisionShape2D = GetNode<CollisionShape2D>("CollisionShape2D");
		_hp = _maxHp;
	}

	public void TakeDamage(int amount)
	{
		if (amount <= 0 || IsDead) return;

		_hp = Math.Max(0, _hp - amount);

		GD.Print($"Enemy {_name} took {amount} damage. Hp: {_hp}");

		if(_hp == 0) Die();
	}

	protected virtual void Die()
	{
		GD.Print($"Enemy {_name} got killed");
		
		QueueFree();
	}
}
