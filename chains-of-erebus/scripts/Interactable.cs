using Godot;
using System;

public partial class Interactable : Area2D
{
	[Export]
	public string InteractName = "";

	[Export]
	public bool IsInteractable = true;

	public Action Interact = () => { };
}
