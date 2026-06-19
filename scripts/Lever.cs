using Godot;
using System;
using System.Runtime.Serialization;

public partial class Lever : Node3D, ITriggerable, IInteractable
{
	[Export]
	private AnimationPlayer animationPlayer;

	static event Action<string> TriggerToggled;

	public string GroupID { get; set; }
	public bool IsInteractedWith { get; set; }
	public override void _Ready()
	{
		Connections.UpdateTriggers += OnUpdateTriggers;
	}

	public override void _Process(double delta)
	{

	}

	public void ToggleState(bool newState)
	{
		string anim = newState ? "toggle-on" : "toggle-off";
		animationPlayer.Play(anim);
	}

	public override void _ExitTree()
	{
		Connections.UpdateTriggers -= OnUpdateTriggers;
	}

	private void OnUpdateTriggers(string groupID, bool state)
	{
		if (GroupID != groupID) return;
		ToggleState(state);
	}

	public void Interact()
	{
		if (!IsInteractedWith)
		{
			IsInteractedWith = true;
			Trigger();
		}
	}

	public void Release()
	{
		if (IsInteractedWith)
		{
			IsInteractedWith = false;
			Trigger();
		}
	}

	public void Trigger()
	{
		TriggerToggled.Invoke(GroupID);
	}
}
