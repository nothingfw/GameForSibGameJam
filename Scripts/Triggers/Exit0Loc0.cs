using Godot;

public partial class Exit0Loc0 : Area2D
{
    [Export] public string TargetScenePath = "res://Scenes/Maps/Location1.tscn";
    [Export] public Vector2 TargetSpawnPosition = new Vector2(100, 200);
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
            GameManager.CurrentScene = 1;
        }
    }
}