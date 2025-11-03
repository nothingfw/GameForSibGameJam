using Godot;
using System;

public partial class Location6 : Node2D
{
	public override void _Ready()
	{
		GetNode<Sprite2D>("Sprite2D2").ZIndex = 1;
		GetNode<Sprite2D>("Sprite2D3").ZIndex = 1;
		GetNode<Sprite2D>("Sprite2D4").ZIndex = 1;
		GetNode<Sprite2D>("Sprite2D5").ZIndex = 1;
	}

}
