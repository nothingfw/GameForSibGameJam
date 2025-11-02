using Godot;

public partial class GameManager : Node
{
    public static Vector2 PlayerSpawnPosition = Vector2.Zero;
    public static int CurrentScene = 0;
    private Node2D _mapInstance;
    public override void _Ready()
    {
        SetProcessInput(true);
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("openMap"))
        {
            if (_mapInstance == null)
            {
                var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/map.tscn");
                _mapInstance = packedScene.Instantiate<Node2D>();
                GetTree().Root.AddChild(_mapInstance);
                GD.Print("Карта открыта");
                Main.IsDialogActive = true;
            }
            else
            {
                GD.Print("Карта закрыта");
                Main.IsDialogActive = false;
                _mapInstance.QueueFree();
                _mapInstance = null;
            }
        }
    }
}