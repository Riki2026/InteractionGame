using Godot;
using System;

public partial class Cone : RigidBody3D, IPickable
{

	public string InteractionMessage { get; set; } = "Press 'E' to Pickup";
	public bool ShowInteractionMessage { get; set; } = true;

	public int MaxInteractionCount { get; set; }
	public int RemainingInteractionCount { get; set; }
	public bool HasLimitedInteractionCount { get; set; } = false;

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{

	}

	public void Interact()
	{
		Pickup();
	}
	public void Release()
	{
		Drop();
	}

	public void Pickup()
	{

	}
	public void Drop()
	{

	}
}
