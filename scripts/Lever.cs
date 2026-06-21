using Godot;
using System;
using System.Net.Http.Headers;
using System.Runtime.Serialization;

public partial class Lever : Trigger, IInteractable
{
	[Export]
	private AnimationPlayer animationPlayer;

	public override void _Ready()
	{
		BaseReady();
		Connections.UpdateTriggers += OnUpdateTriggers;
	}

	public override void _Process(double delta) { }

	public override void Toggle(bool newState)
	{
		string anim = newState ? "toggle-on" : "toggle-off";
		animationPlayer.Play(anim);
	}

	public override void Interact(InteractionContext context)
	{
		if (!InteractionHelper()) return;

		GD.Print("Hello alma");
		InvokeTriggerToggled();
	}

	public override void Release(InteractionContext context)
	{
	}
}
