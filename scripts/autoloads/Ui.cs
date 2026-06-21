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

	private void UpdateInteractionDisplay(Player player, GodotObject obj)
	{
		if (interactionLabel is null || player is null)
		{
			return;
		}

		if (obj is IInteractable intObj)
		{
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
		else
		{
			interactionLabel.Visible = false;
		}
	}
}
