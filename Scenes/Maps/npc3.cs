using Godot;

public partial class npc3 : Area2D
{
    [Export] private Texture2D[] _npcTextures1;
    [Export] private Texture2D[] _npcTextures2;
    private int[] _indexChoices = {0, 1, 2, 3};
    private bool _playerInRange;
    private string[] _dialogues;
    private string[] _choices;
    public override void _Ready()
    {
        if (NPCMemory.GetFlag("TalkedToNPC1"))
        {
            _dialogues = new string[]
            {
                " ", "ЩЩщ 👋", " "
            };
            _choices = new string[]
            {
                "щщЩщЩ👋", "щщЩщЩ👋"
            };
            _indexChoices = new int[] {0};
        }
        else
        {
            _dialogues = new string[]
            {
                " ", "щщЩщЩщ👋", " ", "ЩЩщ!!", " "
            };
            _choices = new string[]
            {
                "здравствуйте 👋", " ", "*и здесь  это...*", " ",  "простите?", "щщщщ?","простите что отвлек, я лучше пойду..", " "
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
        if (_playerInRange && Input.IsActionJustPressed("interact") && Main.IsDialogActive == false)
        {
            var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/Main.tscn");
            var dialogue = packedScene.Instantiate<Main>();
            dialogue.SetDialogues(_dialogues, _npcTextures1, _npcTextures2, _choices, _indexChoices);
            GetTree().Root.AddChild(dialogue);
            NPCMemory.SetFlag("TalkedToNPC3", true);
        }
    }
}