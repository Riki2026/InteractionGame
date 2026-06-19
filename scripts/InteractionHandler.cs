using Godot;
using System;

public partial class InteractionHandler : Node
{
	private static InteractionHandler _instance = null;
	public static InteractionHandler Instance => _instance;

	public static event Action<Player, GodotObject> InteractionEvent;

	private GodotObject lastInteractingObject = null;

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
		InteractionEvent += PlayerInteraction;
	}

	public override void _Process(double delta)
	{

	}

	public void InvokePlayerInteractionEvent(Player player, GodotObject obj)
	{
		InteractionEvent.Invoke(player, obj);
	}

	public void PlayerInteraction(Player player, GodotObject obj)
	{
		if (obj is null)
		{
			if (lastInteractingObject is IInteractable intObj)
			{
				intObj.IsInteractedWith = false;
				lastInteractingObject = null;
			}
		}
		else if (obj is IInteractable intObj)
		{
			if (Input.IsActionPressed("interact") && lastInteractingObject is null)
			{

			}
			else if (Input.IsActionPressed("interact") && lastInteractingObject is not null)
			{
				// intObj.IsInteractedWith = true;
				lastInteractingObject = (GodotObject)intObj;
				intObj.Interact();
			}
		}
	}
}
