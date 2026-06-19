using Godot;
using System;
using System.Linq;

public partial class Game : Node3D
{

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("exit"))
		{
			GD.Print("\n-------------\nEXITING GAME\n");
			GetTree().Quit();
		}
	}
}
