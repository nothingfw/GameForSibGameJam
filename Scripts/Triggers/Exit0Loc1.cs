using Godot;

public partial class Exit0Loc1 : Area2D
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
			GameManager.PlayerSpawnPosition = new Vector2(-1120, 0);
			GetTree().ChangeSceneToFile("res://Scenes/Maps/Location0.tscn");
			GameManager.CurrentScene = 0;
		}
	}
}