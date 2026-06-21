using Godot;
using System;
using System.Collections.Generic;

public partial class Connections : Node
{
	private static Connections _instance = null;
	public static Connections Instance => _instance;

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

	public Dictionary<string, bool> triggerGroups = [];

	public static event Action<string, bool> UpdateTriggers;
	public static event Action<string, bool> UpdateTargets;

	public override void _Ready()
	{
		Trigger.TriggerToggled += OnTriggerToggled;
	}

	public override void _ExitTree()
	{
		Trigger.TriggerToggled -= OnTriggerToggled;
	}
	public override void _Process(double delta)
	{

	}

	public bool AddTriggerGroup(string groupID)
	{
		if (groupID is null) return false;

		return triggerGroups.TryAdd(groupID, false);
	}

	public void OnTriggerToggled(string triggerGroupID)
	{
		if (!triggerGroups.ContainsKey(triggerGroupID))
		{
			GD.PrintErr($"Trigger group '{triggerGroupID}' not found!");

			return;
		}

		// state change
		triggerGroups[triggerGroupID] = !triggerGroups[triggerGroupID];
		UpdateTriggers.Invoke(triggerGroupID, triggerGroups[triggerGroupID]);
		UpdateTargets.Invoke(triggerGroupID, triggerGroups[triggerGroupID]);
	}
}
