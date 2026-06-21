using Godot;
using Microsoft.VisualBasic;
using System;

public partial class Player : CharacterBody3D
{

	[Export]
	private RayCast3D interactionRay;

	[Export]
	private Node3D head;

	[Export]
	private Camera3D camera;

	[Export]
	private Node3D Hand;

	public const float Sensitivity = 0.001f;
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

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
		HandleMovement(delta);

		// HandleInteraction();

		GodotObject obj = null;
		if (interactionRay.IsColliding())
		{
			obj = interactionRay.GetCollider();
		}

		InteractionHandler.Instance.InvokePlayerInteractionEvent(this, obj);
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

	public bool IsHandEmpty()
	{
		return Hand.FindChild("Slot").GetChildCount() == 0;
	}

	public Node3D GetHand()
	{
		return Hand;
	}

	public GodotObject GetItemInHand()
	{
		return Hand.FindChild("Slot").GetChild(0);
	}

	public void SetItemInHand(IPickable item)
	{
		Node slot = Hand.FindChild("Slot");
		Node pickable = item as Node;


		if (slot.GetChildCount() == 0)
		{
			pickable.Reparent(slot);
			// slot.AddChild(item as Node);
		}
	}

	public void RemoveItemInHand()
	{
		Node slot = Hand.FindChild("Slot");

		foreach (var child in slot.GetChildren())
		{
			child.Reparent(GetParent());
			// slot.RemoveChild(child);
			// child.Reparent(Game);
		}
	}

	// private void HandleCameraMovement(double delta)
	// {

	// }

	// private void HandleInteraction()
	// {
	// 	if (interactionRay.GetCollider() is IInteractable intObj)
	// 	{

	// 		InteractableHover.Invoke(intObj);
	// 		if (Input.IsActionJustPressed("interact"))
	// 		{
	// 			intObj.Interact();
	// 		}
	// 	}
	// 	else
	// 	{
	// 		InteractableHover.Invoke(null);
	// 	}
	// }
}
