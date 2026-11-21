using Godot;
using System;
using System.Threading.Tasks;

public partial class PickUp : Node2D
{
	private Interactable _interactable;
	public override void _Ready()
	{
		_interactable = GetNode<Interactable>("Interactable");

		_interactable.Interact += PickUpItem;
	}

	private Task PickUpItem()
	{
		GD.Print("Item got picked up");

		QueueFree();
		
		return Task.CompletedTask;
	}
}
