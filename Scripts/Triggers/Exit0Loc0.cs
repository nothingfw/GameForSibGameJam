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
            GetTree().ChangeSceneToFile("res://Scenes/Maps/Location6.tscn");
            GameManager.PlayerSpawnPosition = new Vector2(1825, 530);
            GameManager.CurrentScene = 1;
        }
    }
}