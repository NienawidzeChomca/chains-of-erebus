using Godot;
using System;

public partial class Player : CharacterBody2D
{
	private enum PlayerState
	{
		Idle,
		Walking,
		Running,
		Crouching,
		Rolling
	}

	private PlayerState _currState = PlayerState.Idle;

	private bool _isRunToggled = false;
	
	[Export] private float _walkSpeed = 150.0f;
	[Export] private float _sprintSpeed = 225.0f;
	[Export] private float _crouchSpeed = 75.0f;

	[Export] private float _rollSpeed = 300f;
	[Export] private float _rollDuration = 0.2f;
	[Export] private float _rollCooldown = 0.4f;

	private bool _isRolling = false;
	private float _rollTimer = 0f;
	private float _cooldownTimer = 0f;
	
	private Vector2 _direction = Vector2.Zero;
	private Vector2 _rollDirection = Vector2.Zero;
	private Vector2 _lastDirection = Vector2.Zero;

	// private PlayerCombat _combat;

	public override void _Ready()
	{
		// _combat = GetNode<PlayerCombat>("AttackArea");
	}

	public override void _PhysicsProcess(double delta)
	{
		// stop player movement if dialogue is active
		if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive)
		{
			Velocity = Vector2.Zero;
			ChangeState(PlayerState.Idle);
			return;
		}
		
		
		float deltaTime = (float)delta;

		ReadInput();

		if (_cooldownTimer > 0)
		{
			_cooldownTimer -= deltaTime;
		}

		UpdateState();
		
		// if(Input.IsActionJustPressed("attack_main") && _currState != PlayerState.Rolling) _combat.Attack();

		switch (_currState)
		{
			case PlayerState.Idle:
				Velocity = Vector2.Zero;
				break;
			case PlayerState.Walking:
				HandleMovement(_walkSpeed);
				break;
			case PlayerState.Running:
				HandleMovement(_sprintSpeed);
				break;
			case PlayerState.Crouching:
				HandleMovement(_crouchSpeed);
				break;
			case PlayerState.Rolling:
				HandleRolling(deltaTime);
				break;
		}

		MoveAndSlide();
	}

	private void ReadInput()
	{
		if (Input.IsActionJustPressed("toggle_run"))
		{
			_isRunToggled = !_isRunToggled;
			GD.Print("run toggle: " + _isRunToggled);
		}
		_direction = Input.GetVector("left", "right", "up", "down")
			.Normalized();
		if (_direction != Vector2.Zero) _lastDirection = _direction;
	}

	private void UpdateState()
	{
		if (_currState == PlayerState.Rolling) return;

		if (Input.IsActionJustPressed("roll") && _cooldownTimer <= 0f)
		{
			ChangeState(PlayerState.Rolling);
			return;
		}
		ChangeState(GetMovementState());
	}

	private void HandleMovement(float speed)
	{
		Velocity = _direction * speed;
	}

	private void HandleRolling(float deltaTime)
	{
		if (_rollDirection == Vector2.Zero) _rollDirection = _lastDirection;
		
		Velocity = _rollDirection * _rollSpeed;

		_rollTimer -= deltaTime;

		if (_rollTimer <= 0f)
		{
			ChangeState(GetMovementState());
		}
	}

	private PlayerState GetMovementState()
	{
		if (_direction == Vector2.Zero)
		{
			return PlayerState.Idle;
		}
		if (Input.IsActionPressed("crouch"))
		{
			return PlayerState.Crouching;
		}

		bool holdingShift = Input.IsActionPressed("sprint");
		bool running = _isRunToggled != holdingShift;

		return running ? PlayerState.Running : PlayerState.Walking;
	}

	private void ChangeState(PlayerState newState)
	{
		if (_currState == newState) return;

		if (_currState == PlayerState.Rolling)
		{
			_cooldownTimer = _rollCooldown;
		}

		_currState = newState;

		if (_currState == PlayerState.Idle)
		{
			GlobalPosition = GlobalPosition.Round();
		}

		if (_currState == PlayerState.Rolling)
		{
			_rollDirection = _direction;
			_rollTimer = _rollDuration;
			
			GD.Print("ULTIMATE ROLL ACTIVATED ❗❗❗");
		}
	}
}
