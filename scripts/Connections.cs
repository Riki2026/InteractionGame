using Godot;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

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
	public Dictionary<string, bool> targetGroups = [];
	public Dictionary<string, string> relations = [];

	public static event Action<string, bool> UpdateTriggers;
	public static event Action<string, bool> UpdateTargets;


	public override void _Ready()
	{
		Trigger.TriggerToggled += OnTriggerToggled;

		relations.Add("trigger1", "target2");
		relations.Add("trigger2", "target1");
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

	public bool AddTargetGroup(string groupID)
	{
		if (groupID is null) return false;

		return targetGroups.TryAdd(groupID, false);
	}

	public bool AddRelation(string triggerGroupID, string targetGroupID)
	{
		if (triggerGroupID is null || targetGroupID is null) return false;
		return relations.TryAdd(triggerGroupID, targetGroupID);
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

		if (!relations.ContainsKey(triggerGroupID))
		{
			GD.PrintErr($"Relation, with triggerGroupID: '{triggerGroupID}', does not exist!");
			return;
		}

		string targetGroupID = relations[triggerGroupID];
		if (!targetGroups.ContainsKey(targetGroupID))
		{
			GD.PrintErr($"Target group '{targetGroupID}' not found!");
			return;
		}

		// state change
		targetGroups[targetGroupID] = triggerGroups[triggerGroupID];
		UpdateTargets.Invoke(targetGroupID, targetGroups[targetGroupID]);
	}
}
