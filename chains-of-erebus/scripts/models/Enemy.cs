using Godot;
using System;

public partial class Enemy : Node
{
	[Export] private string _name = "";
	[Export] private int _damage = 10;
	[Export] private int _hp = 100;
	[Export] private float _movementSpeed = 0.0f;
	
	public void TakeDamage(int amount)
	{
		if (amount <= 0 || _hp <= 0) return;

		_hp = Math.Max(0, _hp - amount);

		GD.Print($"Enemy {_name} took {amount} damage. Hp: {_hp}");

		if(_hp == 0) Die();
	}

	private void Die()
	{
		GD.Print($"Enemy {_name} got killed");
		QueueFree();
	}
}
