using Godot;
using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;

public partial class Key : Node2D
{
	// After interaction _keyName is added to player flags
	[Export] private string _keyName;
	private Interactable _interactable;
	private GlobalFlags _flags;
	public override void _Ready()
	{
		_flags = GetNode<GlobalFlags>("/root/GlobalFlags");

		if (_flags.PlayerFlags.Contains(_keyName))
		{
			QueueFree();
		}

		_interactable = GetNode<Interactable>("Interactable");

		_interactable.Interact = PickUpKey;
	}

	private Task PickUpKey()
	{
		GD.Print($"Key {_keyName} got picked up");

		_flags.PlayerFlags.Add(_keyName);

		QueueFree();
		
		return Task.CompletedTask;
	}
}
