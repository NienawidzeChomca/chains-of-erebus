using Godot;
using System;
using System.Threading.Tasks;

public partial class Interactable : Area2D
{
	[Export]
	public string InteractName = "";

	[Export]
	public bool IsInteractable = true;

	public Func<Task> Interact = () => Task.CompletedTask;
}
