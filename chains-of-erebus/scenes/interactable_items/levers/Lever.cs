using Godot;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

public partial class Lever : Node
{
	// Used to use Receive() method for every node that inherits IReceiver
	[Export] private Godot.Collections.Array<Node> _receiverNodes = new();

	// If false - the lever can only be turned on
	[Export] private bool _isReusable;
	private bool _isTurnedOn;
	private bool _isBusy;
	private AnimationPlayer _animationPlayer;
	private Interactable _interactable;

	public override void _Ready()
	{
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		_interactable = GetNode<Interactable>("Interactable");
		_interactable.Interact += UseLever;
	}

	public async Task UseLever()
	{
		if(_isBusy)
			return;

		_isBusy = true;
		_interactable.IsInteractable = false;
		_isTurnedOn = !_isTurnedOn;

		// Remove await and change into normal playing animations if it shouldn't wait for the animation's end
		if (_isTurnedOn)
			await BasicAnimations.PlayAnimation(_animationPlayer, "turn_on");
		else
		{
			if(_animationPlayer.HasAnimation("turn_off"))
				await BasicAnimations.PlayAnimation(_animationPlayer, "turn_off");
			else
				await BasicAnimations.PlayAnimationBackwards(_animationPlayer, "turn_on");
		}

		// Starts every task at once without waiting for every single one in order, change if needed
		List<Task> tasks = new();

		foreach (Node node in _receiverNodes)
		{
			if(node is IReceiver receiver)
				tasks.Add(receiver.Receive(_isTurnedOn));
			else
				GD.PushWarning($"Tried to interact with {node?.Name} with no IRecever interface");
		}

		await Task.WhenAll(tasks);

		if(_isReusable)
			_interactable.IsInteractable = true;

		_isBusy = false;
	}
}

// To Do: remembering being opened between scenes
// Status: on hold - needs research if this code doesnt need to be remade (I don't like the "lever-turned-on" flags idea)