using Godot;
using System;

public partial class Exit0Loc5 : Area2D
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
			GetTree().ChangeSceneToFile("res://Scenes/Maps/Location4.tscn");
			GameManager.PlayerSpawnPosition = new Vector2(1650, 915);
			GameManager.CurrentScene = 4;
		}
	}
}
