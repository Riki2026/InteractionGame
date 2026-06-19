using Godot;
using System;

public partial class Door : Node3D, ITargetable
{
	[Export]
	private AnimationPlayer animationPlayer;

	[Export]
	public string TriggerGroupID { get; set; }

	public override void _Ready()
	{
		Connections.UpdateTargets += OnUpdateTargets;
	}

	public override void _Process(double delta)
	{

	}

	public void ToggleState(bool newState)
	{
		string anim = newState ? "open" : "close";
		animationPlayer.Play(anim);
	}

	public void OnUpdateTargets(string triggerGID, bool state)
	{
		if (triggerGID != TriggerGroupID) return;

		ToggleState(state);
	}
}
