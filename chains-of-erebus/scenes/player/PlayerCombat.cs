using Godot;
using System;

public partial class PlayerCombat : Area2D
{
	// [Export] private int _attackDmg = 25;
	// [Export] private float _attackCooldown = 0.5f;

	// private float _attackTimer = 0f;

	// public override void _PhysicsProcess(double delta)
	// {
	// 	float deltaTime = (float)delta;
	// 	if (_attackTimer > 0f)
	// 	{
	// 		_attackTimer -= deltaTime;
	// 	}

	// 	Vector2 dir = GetGlobalMousePosition() - GlobalPosition;
	// 	Rotation = dir.Angle();
	// }

	// public void Attack()
	// {
	// 	if (_attackTimer > 0f) return;

	// 	_attackTimer = _attackCooldown;
		
	// 	GD.Print("Player attack!!!!!!!!!!!!!!!!!!!!!!");
	// 	foreach (Node2D body in GetOverlappingBodies())
	// 	{
	// 		if (body is Enemy enemy)
	// 		{
	// 			enemy.TakeDamage(_attackDmg);
	// 		}
	// 	}
	// }
}
