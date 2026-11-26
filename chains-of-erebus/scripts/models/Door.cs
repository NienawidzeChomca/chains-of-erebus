using Godot;
using System;

public abstract partial class Door : Node
{
	[Export]
	protected string _openedFlag;

	protected GlobalFlags _flags;

	public override void _Ready()
	{
		_flags = GetNode<GlobalFlags>("/root/GlobalFlags");

		if (_flags.PlayerFlags.Contains(_openedFlag))
		{
			OpenedBefore();
		}
	}

	protected virtual void Open()
	{
		GD.Print($"Door {_openedFlag} got opened.");

		if (!_flags.PlayerFlags.Contains(_openedFlag))
		{
			_flags.PlayerFlags.Add(_openedFlag);
		}
	}

	protected virtual void OpenedBefore()
	{
		GD.Print($"Door {_openedFlag} got opened on ready.");
	}

	protected virtual void Closed()
	{
		GD.Print($"Door {_openedFlag} is closed.");
	}
}
