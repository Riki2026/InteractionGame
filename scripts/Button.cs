using Godot;
using System;

public partial class Button : Trigger
{
	[Export]
	private AnimationPlayer animationPlayer;
	public override void _Ready()
	{
		BaseReady();
	}

	public override void _Process(double delta)
	{

	}


	public override void SwitchToState(bool newState)
	{
		animationPlayer.Play("toggle");
	}

}
