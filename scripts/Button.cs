using Godot;
using System;

public partial class Button : Trigger, IInteractable
{
	[Export]
	private AnimationPlayer animationPlayer;

	public override string InteractionMessage { get; set; } = "Hold 'E' to interact!";


	public override void _Ready()
	{
		Connections.UpdateTriggers += OnUpdateTriggers;
	}

	public override void _Process(double delta)
	{

	}

	public override void Toggle(bool newState)
	{
		string anim = newState ? "toggle-on" : "toggle-off";
		animationPlayer.Play(anim);
	}

	public override void Interact()
	{
		InvokeTriggerToggled();
	}

	public override void Release()
	{
		InvokeTriggerToggled();
	}

}
