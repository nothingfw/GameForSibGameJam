using Godot;

public partial class GameManager : Node
{
    public static Vector2 PlayerSpawnPosition = Vector2.Zero;
    public static int CurrentScene = 0;
    private Node2D _mapInstance;
    private Node2D _menuInstance;
    private Node _cheatMenuInstance;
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

        if (@event.IsActionPressed("openMenu"))
        {
            if (_menuInstance == null)
            {
                var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/game_menu.tscn");
                _menuInstance = packedScene.Instantiate<Node2D>();
                GetTree().Root.AddChild(_menuInstance);
                GD.Print("Меню открыто");
                Main.IsDialogActive = true;
            }
            else
            {
                GD.Print("Меню закрыто");
                Main.IsDialogActive = false;
                _menuInstance.QueueFree();
                _menuInstance = null;
            }
        }

        if (@event.IsActionPressed("openCheatMenu"))
        {
            if (_cheatMenuInstance == null || !GodotObject.IsInstanceValid(_cheatMenuInstance))
            {
                var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/cheat_menu.tscn");
                _cheatMenuInstance = packedScene.Instantiate();
                GetTree().Root.AddChild(_cheatMenuInstance);
                GD.Print("Меню открыто");
                Main.IsDialogActive = true;
            }
            else
            {
                GD.Print("Меню закрыто");
                Main.IsDialogActive = false;
                _cheatMenuInstance.QueueFree();
                _cheatMenuInstance = null;
            }
        }
    }
}