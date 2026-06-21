using Godot;
using System;

public interface IPickable : IInteractable
{
	void Pickup(InteractionContext context);
	void Drop(InteractionContext context);
}
