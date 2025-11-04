using Godot;
using System;

public partial class Exit0Loc14 : Area2D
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
			GetTree().ChangeSceneToFile("res://Scenes/Maps/Location10.tscn");
			GameManager.PlayerSpawnPosition = new Vector2(1700, 400);
			GameManager.CurrentScene = 10;
		}
	}
}
