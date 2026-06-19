using Godot;
using System;

public interface ITriggerable
{
	[Export]
	string GroupID { get; protected set; }

	void ToggleState(bool newState);
	void Trigger();

	// public void Interact()
	// {
	// 	TriggerToggled.Invoke(GroupID);
	// }

	// protected void BaseReady()
	// {
	// 	if (GroupID is null)
	// 	{
	// 		GroupID = Guid.NewGuid().ToString();
	// 	}

	// 	Connections.Instance.AddTriggerGroup(GroupID);

	// 	Connections.UpdateTriggers += OnUpdateTriggers;
	// }


}
