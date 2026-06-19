using Godot;
using System;

public partial class Player : CharacterBody3D
{

	[Export]
	private RayCast3D interactionRay;

	[Export]
	private Node3D head;

	[Export]
	private Camera3D camera;
	public static event Action<IInteractable> InteractableHover;
	
	public const float Sensitivity = 0.001f;
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	public override void _PhysicsProcess(double delta)
	{
		// Vector3 velocity = Velocity;

		// // Add the gravity.
		// if (!IsOnFloor())
		// {
		// 	velocity += GetGravity() * (float)delta;
		// }

		// // Handle Jump.
		// if (Input.IsActionJustPressed("jump") && IsOnFloor())
		// {
		// 	velocity.Y = JumpVelocity;
		// }

		// // Get the input direction and handle the movement/deceleration.
		// // As good practice, you should replace UI actions with custom gameplay actions.
		// Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
		// Vector3 direction = (head.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		// if (direction != Vector3.Zero)
		// {
		// 	velocity.X = direction.X * Speed;
		// 	velocity.Z = direction.Z * Speed;
		// }
		// else
		// {
		// 	velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		// 	velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		// }

		// Velocity = velocity;
		// MoveAndSlide();
	}

	private void HandleMovement(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
		Vector3 direction = (head.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Process(double delta)
	{
		HandleInteraction();
		HandleMovement(delta);
	}


	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseEvent)
		{
			head.RotateY(-mouseEvent.Relative.X * Sensitivity);
			camera.RotateX(-mouseEvent.Relative.Y * Sensitivity);
			var rot = camera.Rotation;
			camera.Rotation = new(Math.Clamp(rot.X, Mathf.DegToRad(-75), Mathf.DegToRad(75)), rot.Y, rot.Z);
		}
	}

	private void HandleCameraMovement(double delta)
	{

	}

	private void HandleInteraction()
	{
		if (interactionRay.GetCollider() is IInteractable intObj)
		{
			InteractableHover.Invoke(intObj);
			if (Input.IsActionJustPressed("interact"))
			{
				intObj.Interact();
			}
		}
		else
		{
			InteractableHover.Invoke(null);
		}
	}
}
