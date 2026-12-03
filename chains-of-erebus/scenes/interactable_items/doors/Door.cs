using Godot;
using System.Threading.Tasks;

public partial class Door : Node, IReceiver
{
	[Export] public string _openedFlag;
	[Export] private string _keyName = "";
	[Export] private bool _canBeInteractedWith = false;

	private Interactable _interactable;
	private AnimationPlayer _animationPlayer;
	private GlobalFlags _flags;

	public override void _Ready()
	{
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_interactable = GetNode<Interactable>("Interactable");
		_flags = GetNode<GlobalFlags>("/root/GlobalFlags");

		_interactable.Monitorable = _canBeInteractedWith;
		_interactable.Interact = _canBeInteractedWith ? TryToOpen : null;

		if (IsOpened)
			SetOpenedImmediately();
	}

	private bool IsOpened => _flags.PlayerFlags.Contains(_openedFlag);

	public async Task ReceiveSignal(bool value = true)
	{
		if (IsOpened)
			await Close();
		else
			await Open();
	}

	private Task TryToOpen()
	{
		GD.Print($"Door {_openedFlag} was interacted with.");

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
		if (IsOpened)
			return;

		GD.Print($"Door {_openedFlag} got opened.");

		_flags.PlayerFlags.Add(_openedFlag);
		_interactable.Monitorable = false;

		await PlayAnimation("open");
	}

	private async Task Close()
	{
		if (!IsOpened)
			return;

		GD.Print($"Door {_openedFlag} got closed.");

		_flags.PlayerFlags.Remove(_openedFlag);
		_interactable.Monitorable = _canBeInteractedWith;

		if (_animationPlayer.HasAnimation("close"))
			await PlayAnimation("close");
		else
			await PlayAnimationBackwards("open");
	}

	private void SetOpenedImmediately()
	{
		_interactable.Monitorable = false;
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
		GD.Print($"Door {_openedFlag} is closed.");
	}
}
