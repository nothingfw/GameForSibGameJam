using Godot;
using System;

public partial class Exit1Locations10 : Area2D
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
			GetTree().ChangeSceneToFile("res://Scenes/Maps/Location12.tscn");
			GameManager.PlayerSpawnPosition = new Vector2(0, 0);
			GameManager.CurrentScene = 12;
		}
	}
}
