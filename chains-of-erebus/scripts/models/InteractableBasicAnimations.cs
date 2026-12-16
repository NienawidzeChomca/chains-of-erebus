using Godot;
using System;
using System.Threading.Tasks;

// To do: change it into a static class bruh

// To do: check what happens if scenes get swapped

// Main point of this class is for quicker implementations of animations that happen in many scenes and need to be awaited
// (I'm not sure if this is optimal, but I think it makes things a bit easier when working with interactions)
public partial class BasicAnimations : Node
{
	protected AnimationPlayer _animationPlayer;

	// This method's main purpose is to set objects instantly to open on scene load
	// For now it only supports setting to the end of animation because other usage wasn't needed, implement if needed
	protected void SetImmediately(string animation)
	{
		_animationPlayer.Play(animation);
		_animationPlayer.Seek(
			_animationPlayer.CurrentAnimationLength,
			true
		);
	}

	protected async Task PlayAnimation(string animation)
	{
		_animationPlayer.Play(animation);
		await ToSignal(
			_animationPlayer,
			AnimationPlayer.SignalName.AnimationFinished
		);
	}

	protected async Task PlayAnimationBackwards(string animation)
	{
		_animationPlayer.PlayBackwards(animation);
		await ToSignal(
			_animationPlayer,
			AnimationPlayer.SignalName.AnimationFinished
		);
	}
}
