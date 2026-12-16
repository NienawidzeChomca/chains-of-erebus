using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public partial class InteractingComponent : Area2D
{
	private List<Interactable> _currentInteractions = new();

	[Export]
	public bool CanInteract = true;
	
	private Interactable _nearest;

	public override void _Process(double delta)
	{
		if (_currentInteractions.Count > 0 && CanInteract)
		{
			// To Do needs to be reworked to skip interactables with IsInteractable == false
			_nearest = _currentInteractions.MinBy(
				area => GlobalPosition.DistanceSquaredTo(area.GlobalPosition)
			);
		}
		else
		{
			_nearest = null;
		}
		// GD.Print($"Can interact: {CanInteract}"); // for debugging
	}

	public override async void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("interact") && CanInteract && _nearest != null)
		{
			CanInteract = false;

			try
			{
				await _nearest.Interact.Invoke();
			}
			finally
			{
				CanInteract = true;
			}
		}
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is Interactable interactable && interactable.IsInteractable)
		{
			_currentInteractions.Add(interactable);
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (area is Interactable interactable && interactable.IsInteractable)
		{
			_currentInteractions.Remove(interactable);
		}
	}
}
