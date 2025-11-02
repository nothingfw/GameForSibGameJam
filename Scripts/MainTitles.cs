using Godot;

public partial class MainTitles : Node2D
{
	public void _on_start_button_pressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Maps/Location0.tscn");
	}
}
