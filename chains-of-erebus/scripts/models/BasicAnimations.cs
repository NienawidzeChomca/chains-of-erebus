using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// To do: check what happens if scenes get swapped

// Main point of this class is for quicker implementations of animations that happen in many scenes and need to be awaited
// (I'm not sure if this is optimal, but I think it makes things a bit easier when working with interactions)
public static partial class BasicAnimations
{

	// This method's main purpose is to set objects instantly to open on scene load
	// For now it only supports setting to the end of animation because other usage wasn't needed, implement if needed
	public static void SetImmediately(AnimationPlayer animationPlayer, string animation)
	{
		animationPlayer.Play(animation);
		animationPlayer.Seek(
			animationPlayer.CurrentAnimationLength,
			true
		);
	}

	public static async Task PlayAnimation(AnimationPlayer animationPlayer, string animation)
	{
		animationPlayer.Play(animation);
		await animationPlayer.ToSignal(
			animationPlayer,
			AnimationPlayer.SignalName.AnimationFinished
		);
	}

	public static async Task PlayAnimationBackwards(AnimationPlayer animationPlayer, string animation)
	{
		animationPlayer.PlayBackwards(animation);
		await animationPlayer.ToSignal(
			animationPlayer,
			AnimationPlayer.SignalName.AnimationFinished
		);
	}
}
