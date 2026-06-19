using Godot;
using Godot.NativeInterop;
using System;

public partial class Ui : Node
{
	[Export]
	private Label interactionLabel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		interactionLabel.Visible = false;
		Player.InteractableHover += PlayerInteractionEvent;
	}

	//unsubscribe
	public override void _ExitTree()
	{
		Player.InteractableHover -= PlayerInteractionEvent;
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	private void PlayerInteractionEvent(IInteractable intObj)
	{
		if (interactionLabel == null)
		{
			return;
		}

		interactionLabel.Visible = intObj is not null;
	}
}
