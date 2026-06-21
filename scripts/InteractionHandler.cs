using Godot;
using System;

public partial class InteractionHandler : Node
{
	private static InteractionHandler _instance = null;
	public static InteractionHandler Instance => _instance;

	public static event Action<InteractionContext> InteractionEvent;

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
		if (obj is not IInteractable) return;

		InteractionContext context = new(player, obj as IInteractable);
		InteractionEvent.Invoke(context);
	}

	public void HandleInteraction(InteractionContext context)
	{
		if (context.Player.IsHandEmpty())
		{
			InteractionNormal(context);
		}
		else
		{
			InteractionWithItem(context);
		}
	}

	public void InteractionNormal(InteractionContext context)
	{
		IInteractable currentInteractable = context.InteractableObject;

		if (lastInteractingObject != null)
		{
			if (!Input.IsActionPressed("interact") || currentInteractable != lastInteractingObject)
			{
				lastInteractingObject.Release(context);
				lastInteractingObject = null;
			}

			return;
		}

		if (currentInteractable != null)
		{
			if (Input.IsActionJustPressed("interact"))
			{
				lastInteractingObject = currentInteractable;
				currentInteractable.Interact(context);
			}
		}
	}

	public void InteractionWithItem(InteractionContext context)
	{
		InteractionNormal(context);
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
