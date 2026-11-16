using Godot;
using System;
using System.Collections.Generic;

public partial class InteractingComponent : Area2D
{
	private List<Area2D> CurrentInteractions = new();

	[Export]
	public bool CanInteract = true;
	
	public override void _Process(double delta)
	{
		
	}

	private void OnAreaEntered(Area2D area)
	{
		CurrentInteractions.Add(area);
	}

	private void OnAreaExited(Area2D area)
	{
		CurrentInteractions.Remove(area);
	}
}
