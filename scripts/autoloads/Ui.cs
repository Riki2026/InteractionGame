using Godot;
using Godot.NativeInterop;
using System;

public partial class Ui : Node
{
	[Export]
	private Label interactionLabel;

	private string BaseInteractionMessage = "Press 'E' to interact!";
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

	private void UpdateInteractionDisplay(InteractionContext context)
	{
		IInteractable intObj = context.InteractableObject;

		if (interactionLabel is null || context.Player is null)
		{
			return;
		}

		if (intObj.ShowInteractionMessage)
		{
			interactionLabel.Visible = true;

			if (intObj.InteractionMessage is null)
			{
				interactionLabel.Text = BaseInteractionMessage;
			}
			else
			{
				interactionLabel.Text = intObj.InteractionMessage;
			}
		}
		else
		{
			interactionLabel.Visible = false;
		}
	}
}
