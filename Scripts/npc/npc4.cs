using Godot;

public partial class npc4 : Area2D
{
    [Export] private Texture2D[] _npcTextures1;
    [Export] private Texture2D[] _npcTextures2;
    private int[] _indexChoices = {0};
    private bool _playerInRange;
    private string[] _dialogues =
    {
        "щ-щ-щ-щ-щ", "щщ...", "Щ!"
    };
    private string[] _choices =
    {
        "щ?", "ЩЩЩ!!!"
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
            dialogue.SetDialogues(_dialogues, _npcTextures1, _npcTextures2, _choices, _indexChoices);
            GetTree().Root.AddChild(dialogue);
            NPCMemory.SetFlag("TalkedToNPC4", true);
        }
    }
}