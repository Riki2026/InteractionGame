using Godot;
using System;

public abstract partial class Trigger : Node3D, IInteractable
{

	[Export]
	public string GroupID { get; set; }
	[Export]
	public int MaxInteractionCount { get; set; }
	[Export]
	public int RemainingInteractionCount { get; set; }
	[Export]
	public virtual string InteractionMessage { get; set; }
	[Export]
	public bool ShowInteractionMessage { get; set; } = true;

	[Export]
	public bool HasLimitedInteractionCount { get; set; } = false;

	public abstract void Toggle(bool newState);
	public static event Action<string> TriggerToggled;

	public abstract void Interact(InteractionContext context);
	public abstract void Release(InteractionContext context);

	protected bool InteractionHelper()
	{
		if (HasLimitedInteractionCount)
		{
			// if (MaxInteractionCount == 0)
			// {
			// 	GD.PrintErr("MaxInteractionCount not defined!");
			// }

			if (RemainingInteractionCount <= 0)
			{
				ShowInteractionMessage = false;
				return false;
			}
			else
			{
				RemainingInteractionCount--;
				// InteractionMessage = RemainingInteractionCount.ToString();
				return true;
			}
		}
		else
		{
			return true;
		}
	}

	public void InvokeTriggerToggled()
	{
		TriggerToggled?.Invoke(GroupID);
	}

	protected void BaseReady()
	{
		if (GroupID is null)
		{
			GD.PrintErr($"Trigger group ID  is null!");

			return;
		}

		ShowInteractionMessage = !(HasLimitedInteractionCount && RemainingInteractionCount <= 0);

		Connections.Instance.AddTriggerGroup(GroupID);

		Connections.UpdateTriggers += OnUpdateTriggers;
	}

	public override void _ExitTree()
	{
		Connections.UpdateTriggers -= OnUpdateTriggers;
	}

	protected virtual void OnUpdateTriggers(string groupID, bool state)
	{
		if (GroupID != groupID) return;
		Toggle(state);
	}
}
