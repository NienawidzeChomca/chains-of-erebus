using Godot;
using System.Threading.Tasks;

public partial class Door : Node, IReceiver
{
	[Export] public string OpenedFlag;
	[Export] private string _keyName = "";
	[Export] private bool _canBeInteractedWith = false;

	private Interactable _interactable;
	private AnimationPlayer _animationPlayer;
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
			SetOpenedImmediately();
		}
	}

	public async Task Receive(bool value = true)
	{
		if (value)
			await Open();
		else
			await Close();
	}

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

		await PlayAnimation("open");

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
			await PlayAnimation("close");
		else
			await PlayAnimationBackwards("open");

		_interactable.IsInteractable = _canBeInteractedWith;
		_isAnimating = false;
	}

	private void SetOpenedImmediately()
	{
		_interactable.IsInteractable = false;
		_animationPlayer.Play("open");
		_animationPlayer.Seek(
			_animationPlayer.CurrentAnimationLength,
			true
		);
	}

	private async Task PlayAnimation(string animation)
	{
		_animationPlayer.Play(animation);
		await ToSignal(
			_animationPlayer,
			AnimationPlayer.SignalName.AnimationFinished
		);
	}

	private async Task PlayAnimationBackwards(string animation)
	{
		_animationPlayer.PlayBackwards(animation);
		await ToSignal(
			_animationPlayer,
			AnimationPlayer.SignalName.AnimationFinished
		);
	}

	private void Closed()
	{
		GD.Print($"Door {OpenedFlag} is closed.");
	}
}
