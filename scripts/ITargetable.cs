using Godot;
using System;

public interface ITargetable
{
	string TriggerGroupID { get; set; }
	void ToggleState(bool newState);
}
