using Godot;
using System;

public partial class WinLayer : CanvasLayer
{
	public override void _Ready()
	{
		Visible = false;
	}

	public void TriggerWin()
	{
		Visible = true;
	}

	public void RestartGame()
	{
		Visible = false;
	}
}
