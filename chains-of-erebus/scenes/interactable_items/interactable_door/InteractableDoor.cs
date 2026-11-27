using Godot;
using System;
using System.Threading.Tasks;

public partial class InteractableDoor : Door
{
	[Export]
	private string _keyName = "";

	private Interactable _interactable;
	private AnimationPlayer _animationPlayer;

	public override void _Ready()
	{
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_interactable = GetNode<Interactable>("Interactable");
		_interactable.Interact = TryToOpen;

		base._Ready();
	}

	private Task TryToOpen()
	{
		GD.Print($"Door {_openedFlag} was interacted with.");

		if (_flags.PlayerFlags.Contains(_keyName) || _keyName == "")
		{
			Open();
		}
		else
		{
			Closed();
		}

		return Task.CompletedTask;
	}

	protected override void Open()
	{
		base.Open();

		_interactable.QueueFree();
		_animationPlayer.Play("open");
	}

	protected override void OpenedBefore()
	{
		base.OpenedBefore();

		_interactable.QueueFree();
		_animationPlayer.Play("open");
    	_animationPlayer.Seek(_animationPlayer.CurrentAnimationLength, true);
	}
}
