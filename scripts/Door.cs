using Godot;
using System;

public partial class Door : Target
{
	[Export]
	private AnimationPlayer animationPlayer;

	// public event Action<bool> LeverToggledDoor;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BaseReady();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void SwitchToState(bool newState)
	{
		string anim = newState ? "open" : "close";
		animationPlayer.Play(anim);
	}

}
