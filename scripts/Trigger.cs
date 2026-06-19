using Godot;
using System;

public abstract partial class Trigger : Node3D, IInteractable
{
	[Export]
	public string GroupID { get; protected set; } = null;

	public static event Action<string> TriggerToggled;

	public abstract void SwitchToState(bool state);

	public void Interact()
	{
		TriggerToggled.Invoke(GroupID);
	}

	protected void BaseReady()
	{
		if (GroupID is null)
		{
			GroupID = Guid.NewGuid().ToString();
		}

		Connections.Instance.AddTriggerGroup(GroupID);

		Connections.UpdateTriggers += OnUpdateTriggers;
	}

	public override void _ExitTree()
	{
		Connections.UpdateTriggers -= OnUpdateTriggers;
	}

	private void OnUpdateTriggers(string groupID, bool state)
	{
		if (GroupID != groupID) return;
		SwitchToState(state);
	}
}
