using Godot;
using System;

public partial class Lever : Trigger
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
		string anim = newState ? "toggle-on" : "toggle-off";
		animationPlayer.Play(anim);
	}
}
