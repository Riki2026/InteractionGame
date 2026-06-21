using Godot;
using System;

public interface IPickable : IInteractable
{
	void Pickup();
	void Drop();
}
