using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 300.0f;
	[Export] public float SprintSpeed = 450.0f;

	[Export] public float RollSpeed = 600f;
	[Export] public float RollDuration = 0.2f;
	[Export] public float RollCooldown = 0.4f;

	private bool isRolling = false;
	private float rollTimer = 0f;
	private float cooldownTimer = 0f;
	
	private Vector2 rollDirection = Vector2.Right;

	public override void _PhysicsProcess(double delta)
	{
		float deltaTime = (float)delta;
		
		Vector2 direction = Input.GetVector("left", "right", "up", "down");
		
		// calculate remaining cooldown time
		if (cooldownTimer > 0)
		{
			cooldownTimer -= deltaTime;
		}
		
		// roll start
		if (!isRolling &&
		    cooldownTimer <= 0 &&
		    Input.IsActionJustPressed("roll"))
		{
			isRolling = true;
			rollDirection = direction;
			rollTimer = RollDuration;
		}
		
		// rolling movement
		if (isRolling)
		{
			Velocity = rollDirection * RollSpeed;

			rollTimer -= deltaTime;

			if (rollTimer <= 0)
			{
				isRolling = false;
				cooldownTimer = RollCooldown;
			}

			GD.Print("ULTIMATE ROLL ACTIVATED ❗❗❗");
		}
		// regular movement
		else
		{
			bool isSprinting = Input.IsActionPressed("sprint");

			float currentSpeed = isSprinting ? SprintSpeed : Speed;

			Velocity = direction * currentSpeed;
		}
		
		MoveAndSlide();
	}
}
