using Godot;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

public partial class Lever : Node2D
{
	[Export] private Godot.Collections.Array<Node> _receiverNodes = new();
	[Export] private bool _isReusable;
	private bool _isTurnedOn;
	private bool _isBusy;
	private Interactable _interactable;

	public override void _Ready()
	{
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
