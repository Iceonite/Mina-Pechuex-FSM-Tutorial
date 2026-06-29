using Godot;
using System;

public partial class OrangeState : State
{
	public override void Enter()
	{
		GetNode<Node3D>("Light").Visible = true;
		GetNode<Timer>("Timer").Start();
		GD.Print("Entered Orange State");
	}

	public override void Exit()
	{
		GetNode<Node3D>("Light").Visible = false;
		GetNode<Timer>("Timer").Stop();
		GD.Print("Exited Orange State");
	}	

	private void _OnTimerTimeout()
	{
		fsm.StateTransition("Red");
	}
}
