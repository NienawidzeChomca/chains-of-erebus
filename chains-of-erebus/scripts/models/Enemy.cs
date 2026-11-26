using Godot;
using System;

public partial class Enemy : Node
{
	[Export]
	public string EnemyName = "";
	[Export]
	public int Damage = 10;
	public int Hp = 100;

	
	public void TakeDamage(int amount)
	{
		if (amount <= 0 || Hp <= 0) return;

		Hp = Math.Max(0, Hp - amount);

		GD.Print($"Enemy {EnemyName} took {amount} damage. Hp: {Hp}");

		if(Hp == 0) Die();
	}

	private void Die()
	{
		GD.Print($"Enemy {EnemyName} got killed");
		QueueFree();
	}
	
}
