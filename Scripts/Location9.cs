using Godot;
using System;

public partial class Location9 : Node2D
{
	public override void _Ready()
	{
		GetNode<Sprite2D>("Sprite2D3").ZIndex = 1;
	}
}
