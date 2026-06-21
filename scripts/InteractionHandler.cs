using Godot;
using System;

public partial class InteractionHandler : Node
{
	private static InteractionHandler _instance = null;
	public static InteractionHandler Instance => _instance;

	public static event Action<Player, GodotObject> InteractionEvent;

	private IInteractable lastInteractingObject = null;

	public override void _EnterTree()
	{
		if (_instance == null)
		{
			_instance = this;
		}
		else
		{
			QueueFree();
		}
	}
	public override void _Ready()
	{
		// InteractionEvent += PlayerInteraction;
		InteractionEvent += HandleInteraction;
	}

	public override void _ExitTree()
	{
		// InteractionEvent -= PlayerInteraction;
		InteractionEvent -= HandleInteraction;
	}


	public override void _Process(double delta)
	{

	}

	public void InvokePlayerInteractionEvent(Player player, GodotObject obj)
	{
		InteractionEvent.Invoke(player, obj);
	}

	public void HandleInteraction(Player player, GodotObject obj)
	{
		if (player.IsHandEmpty())
		{
			InteractionNormal(player, obj);
		}
		else
		{
			InteractionWithItem(player, obj);
		}
	}

	public void InteractionNormal(Player player, GodotObject obj)
	{
		IInteractable currentInteractable = obj as IInteractable;

		if (lastInteractingObject != null)
		{
			if (!Input.IsActionPressed("interact") || currentInteractable != lastInteractingObject)
			{
				lastInteractingObject.Release();
				lastInteractingObject = null;
			}

			return;
		}

		if (currentInteractable != null)
		{
			if (Input.IsActionJustPressed("interact"))
			{
				lastInteractingObject = currentInteractable;
				currentInteractable.Interact();
			}
		}
	}

	public void InteractionWithItem(Player player, GodotObject obj)
	{

	}


	// public void PlayerInteraction(Player player, GodotObject obj)
	// {
	// 	IInteractable currentInteractable = obj as IInteractable;

	// 	if (lastInteractingObject != null)
	// 	{
	// 		if (!Input.IsActionPressed("interact") || currentInteractable != lastInteractingObject)
	// 		{
	// 			lastInteractingObject.Release();
	// 			lastInteractingObject = null;
	// 		}

	// 		return;
	// 	}

	// 	if (currentInteractable != null)
	// 	{
	// 		if (Input.IsActionJustPressed("interact"))
	// 		{
	// 			lastInteractingObject = currentInteractable;
	// 			currentInteractable.Interact();
	// 		}
	// 	}
	// }
}
