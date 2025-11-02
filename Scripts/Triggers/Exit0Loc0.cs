using Godot;

public partial class Exit0Loc0 : Area2D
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
            GetTree().ChangeSceneToFile("res://Scenes/Maps/Location1.tscn");
        }
    }
}