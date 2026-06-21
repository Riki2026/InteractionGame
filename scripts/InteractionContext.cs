using Godot;
using System;

public class InteractionContext
{
	public Player Player { get; set; }
	public IInteractable InteractableObject { get; set; }

	public InteractionContext(Player p, IInteractable iO)
	{
		Player = p;
		InteractableObject = iO;
	}
}
