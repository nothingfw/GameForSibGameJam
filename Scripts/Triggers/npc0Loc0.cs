using Godot;

public partial class npc0Loc0 : Area2D
{
    [Export] private Texture2D[] _npcTextures;
    private int[] _indexChoices = null;
    private bool _playerInRange;
    private string[] _dialogues =
    {
        "Это ж тоже я!", "Ну да ладно...", "(конец демо)"
    };
    private string[] _choices =
    {
        "Это ж тоже я!", "Ну да ладно...", "(конец демо)"
    };

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node body)
    {
        if (body.IsInGroup("player"))
        {
            _playerInRange = true;
            Player.ShowHint("Press E");
        }
    }

    private void OnBodyExited(Node body)
    {
        if (body.IsInGroup("player"))
        {
            _playerInRange = false;
            Player.HideHint();
        }
    }

    public override void _Process(double delta)
    {
        if (_playerInRange && Input.IsActionJustPressed("interact") && Main.IsDialogActive == false)
        {
            var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/Main.tscn");
            var dialogue = packedScene.Instantiate<Main>();
            dialogue.SetDialogues(_dialogues, _npcTextures, _choices, _indexChoices);
            GetTree().Root.AddChild(dialogue);
        }
    }
}