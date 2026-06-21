using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class Button : Trigger, IInteractable
{
	[Export]
	private AnimationPlayer animationPlayer;

	public override string InteractionMessage { get; set; } = "Hold 'E' to interact!";

	private double cooldown = 0;
	public override void _Ready()
	{
		Connections.UpdateTriggers += OnUpdateTriggers;
	}

	public override void _Process(double delta)
	{
		cooldown = Math.Max(0, cooldown - 0.1f);
	}

	public override void Toggle(bool newState)
	{
		string anim = newState ? "toggle-on" : "toggle-off";
		animationPlayer.Play(anim);
	}

	public override void Interact(InteractionContext context)
	{
		if (cooldown != 0f) return;
		InvokeTriggerToggled();
		cooldown = 5f;
	}

	public override void Release(InteractionContext context)
	{
		InvokeTriggerToggled();
	}

}
