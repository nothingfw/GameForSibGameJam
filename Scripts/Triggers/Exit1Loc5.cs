using Godot;
using System;

public partial class Exit1Loc5 : Area2D
{
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body.IsInGroup("player"))
		{
			GD.Print("Игрок зашёл в триггер");
			GetTree().ChangeSceneToFile("res://Scenes/Maps/Location2.tscn");
			GameManager.PlayerSpawnPosition = new Vector2(1250, 150);
			GameManager.CurrentScene = 2;
		}
	}
}
