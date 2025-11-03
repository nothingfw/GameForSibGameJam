using Godot;
using System;

public partial class Exit0Loc4 : Area2D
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
			GetTree().ChangeSceneToFile("res://Scenes/Maps/Location3.tscn");
			GameManager.PlayerSpawnPosition = new Vector2(1823, 951);
			GameManager.CurrentScene = 3;
		}
	}
}
