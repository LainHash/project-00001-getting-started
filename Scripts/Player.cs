using Godot;
using System;

public partial class Player : CharacterBody3D
{
	private Vector2 _inputDirection = Vector2.Zero;

	public override void _UnhandledKeyInput(InputEvent @event)
	{
		_inputDirection = Input.GetVector("move_right", "move_left", "move_backward", "move_forward");
	}

	private void HandleMovement()
	{
		if (_inputDirection == Vector2.Zero)
		{
			Velocity = Vector3.Zero;
			return;
		}

		float moveSpeed = 5;
		Vector3 moveDirection = new Vector3(_inputDirection.X, 0, _inputDirection.Y).Normalized();
		Velocity = moveDirection * moveSpeed;

	}

	public override void _PhysicsProcess(double delta)
	{
		HandleMovement();
		MoveAndSlide();
	}

}
