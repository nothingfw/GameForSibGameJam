using Godot;

public partial class npc7 : Area2D
{
    [Export] private Texture2D[] _npcTextures1;
    [Export] private Texture2D[] _npcTextures2;
    private int[] _indexChoices = null;
    private bool _playerInRange;

    private string[] _dialogues;
    private string[] _choices = null;

    public override void _Ready()
    {
        if (NPCMemory.GetFlag("TalkedToNPC4"))
        {
            _dialogues = new string[]
            {
                "щ-щ-щ-щ-щ",
                "щщ...",
                "Щ!"
            };
        }
        else
        {
            _dialogues = new string[]
            {
                "1",
                "2",
                "3"
            };
        }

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
        if (_playerInRange && Input.IsActionJustPressed("interact") && !Main.IsDialogActive)
        {
            var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/Main.tscn");
            var dialogue = packedScene.Instantiate<Main>();
            dialogue.SetDialogues(_dialogues, _npcTextures1, _npcTextures2, _choices, _indexChoices);
            GetTree().Root.AddChild(dialogue);
        }
    }
}