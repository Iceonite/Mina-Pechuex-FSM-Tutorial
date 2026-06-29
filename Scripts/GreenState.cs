using Godot;
using System;

public partial class GreenState : State
{
	public override void Enter()
	{
		GetNode<Node3D>("Light").Visible = true;
		GetNode<Timer>("Timer").Start();
		GD.Print("Entered Green State");
	}

	public override void Exit()
	{
		GetNode<Node3D>("Light").Visible = false;
		GetNode<Timer>("Timer").Stop();
		GD.Print("Exited Green State");
	}	

	private void _OnTimerTimeout()
	{
		fsm.StateTransition("Orange");
	}
}
