using Godot;
using System;

public partial class Location10 : Node2D
{
	public override void _Ready()
	{
		GetNode<Sprite2D>("Sprite2D8").ZIndex = 1;
		GetNode<Sprite2D>("Sprite2D9").ZIndex = 1;
	}
}
