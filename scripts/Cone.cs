using Godot;
using System;

public partial class Cone : RigidBody3D, IPickable
{
	[Export]
	private CollisionShape3D Collision;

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
		// if (IsPickedUp)
		// {
		// 	Node3D parent = GetParent() as Node3D;
		// 	Position = parent.Position;
		// 	Rotation = parent.Rotation;
		// }
	}

	public void Interact(InteractionContext context)
	{
		if (context.Player.IsHandEmpty())
		{
			Pickup(context);
		}
		else
		{
			if (context.Player.GetItemInHand() == this)
			{
				Drop(context);
			}
		}
		Pickup(context);
	}
	public void Release(InteractionContext context)
	{
		// Drop(context);
	}

	public void Pickup(InteractionContext context)
	{
		// Tween tween = CreateTween();
		context.Player.SetItemInHand(this);

		Position = Vector3.Zero;
		Rotation = Vector3.Zero;
		Freeze = true;
		Collision.Disabled = true;
	}

	public void Drop(InteractionContext context)
	{
		context.Player.RemoveItemInHand();

		Freeze = false;
		Collision.Disabled = false;
		ApplyCentralImpulse(new(0f, 0.5f, 0f));
	}
}
