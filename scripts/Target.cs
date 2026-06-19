using Godot;
using System;

public abstract partial class Target : Node3D
{
	[Export]
	public string GroupID { get; protected set; } = null;

	public abstract void SwitchToState(bool newState);
	protected void BaseReady()
	{
		if (GroupID is null)
		{
			GroupID = Guid.NewGuid().ToString();
		}

		Connections.Instance.AddTargetGroup(GroupID);

		Connections.UpdateTargets += OnUpdateTargets;
	}

	public override void _ExitTree()
	{
		Connections.UpdateTargets -= OnUpdateTargets;
	}

	private void OnUpdateTargets(string groupID, bool state)
	{
		if (GroupID != groupID) return;
		SwitchToState(state);
	}
}
