using Godot;
using System;

public partial class Location15 : Node2D
{
	public override void _Ready()
	{
		GetNode<Sprite2D>("Sprite2D2").ZIndex = 1;
	}
}
