using Godot;
using Microsoft.VisualBasic;
using System;
using System.Diagnostics;

public interface IInteractable
{
	// UI
	string InteractionMessage { get; set; }
	bool ShowInteractionMessage { get; set; }

	// COUNT
	int MaxInteractionCount { get; set; }
	int RemainingInteractionCount { get; set; }
	bool HasLimitedInteractionCount { get; set; }

	void Interact(InteractionContext context);
	void Release(InteractionContext context);
}
