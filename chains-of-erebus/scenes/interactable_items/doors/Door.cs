using Godot;
using System.Threading.Tasks;

public partial class Door : StaticBody2D, IReceiver
{
	// Flag that is emitted when door is opened
	// If this flag is already in PlayerFlags - doors get opened automatically
	[Export] public string OpenedFlag;
	
	// Only matters when doors are interactable, if empty then doors need no key to be opened
	// Levers skip over keys (wouldn't make much sense)
	[Export] private string _keyName = "";
	[Export] private bool _canBeInteractedWith = false;
	private AnimationPlayer _animationPlayer;
	private Interactable _interactable;
	private GlobalFlags _flags;
	private bool _isOpen = false;
	private bool _isAnimating = false;
	private bool HasFlag => !string.IsNullOrWhiteSpace(OpenedFlag);

	public override void _Ready()
	{
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_interactable = GetNode<Interactable>("Interactable");
		_flags = GetNode<GlobalFlags>("/root/GlobalFlags");

		_interactable.IsInteractable = _canBeInteractedWith;
		
		if (_canBeInteractedWith)
			_interactable.Interact += TryToOpen;

		if (HasFlag && _flags.PlayerFlags.Contains(OpenedFlag))
		{
			_isOpen = true;
			_interactable.IsInteractable = false;
			BasicAnimations.SetImmediately(_animationPlayer, "open");
		}
	}

	public async Task Receive(bool value = true)
	{
		if (value)
			await Open();
		else
			await Close();
	}

	// Function when player tries to interact with the doors, is skipped when using Receive()
	private Task TryToOpen()
	{
		GD.Print($"Door {OpenedFlag} was interacted with.");

		if (!string.IsNullOrEmpty(_keyName) &&
			!_flags.PlayerFlags.Contains(_keyName))
		{
			Closed();
			return Task.CompletedTask;
		}

		return Open();
	}

	private async Task Open()
	{
		if (_isOpen || _isAnimating)
			return;

		GD.Print($"Door {OpenedFlag} got opened.");

		_isOpen = true;
		_isAnimating = true;

		if (HasFlag)
			_flags.PlayerFlags.Add(OpenedFlag);

		_interactable.IsInteractable = false;

		await BasicAnimations.PlayAnimation(_animationPlayer, "open");

		_isAnimating = false;
	}

	private async Task Close()
	{
		if (!_isOpen || _isAnimating)
			return;

		GD.Print($"Door {OpenedFlag} got closed.");

		_isOpen = false;
		_isAnimating = true;

		_flags.PlayerFlags.Remove(OpenedFlag);

		if (_animationPlayer.HasAnimation("close"))
			await BasicAnimations.PlayAnimation(_animationPlayer, "close");
		else
			await BasicAnimations.PlayAnimationBackwards(_animationPlayer, "open");

		_interactable.IsInteractable = _canBeInteractedWith;
		_isAnimating = false;
	}

	// Function to inform player when the doors are closed (for example some text or sound)
	private void Closed()
	{
		GD.Print($"Door {OpenedFlag} is closed.");
	}
}
