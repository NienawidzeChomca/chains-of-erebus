using Godot;
using System;

public interface IBullet
{
	public int Damage {get; set;}
	public float Speed{get; set;}
	public float MaxDistance{get; set;}
}
