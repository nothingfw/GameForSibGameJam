using Godot;
using System;

public partial class Exit0Loc3 : Area2D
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
			GameManager.PlayerSpawnPosition = new Vector2(1847, 842);
			GameManager.CurrentScene = 2;
		}
	}
}
