using Godot;
using Godot.NativeInterop;
using System;

public partial class Ui : Node
{
	[Export]
	private Label interactionLabel;

	public override void _Ready()
	{
		interactionLabel.Visible = false;
		InteractionHandler.InteractionEvent += UpdateInteractionDisplay;
	}

	//unsubscribe
	public override void _ExitTree()
	{
		InteractionHandler.InteractionEvent -= UpdateInteractionDisplay;
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	private void UpdateInteractionDisplay(Player player, GodotObject obj)
	{
		if (interactionLabel is null || player is null)
		{
			return;
		}

		interactionLabel.Visible = obj is IInteractable intObj;
	}
}
