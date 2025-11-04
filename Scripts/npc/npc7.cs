using Godot;

public partial class npc7 : Area2D
{
    [Export] private Texture2D[] _npcTextures1;
    [Export] private Texture2D[] _npcTextures2;
    private int[] _indexChoices = {0,1,2};
    private bool _playerInRange;

    private string[] _dialogues;
    private string[] _choices;
    
    public override void _Ready()
    {
        if (NPCMemory.GetFlag("TalkedToNPC1"))
        {
            _dialogues = new string[]
            {
                " ", "ЩщщЩщ👋", " "
            };
            _choices = new string[]
            {
                "щЩщЩ👋", "щЩщЩ👋",
            };
            _indexChoices = new int[] {0};
        }
        else
        {
            _dialogues = new string[]
            {
                " ", "щщщщЩ👋", "*показывает на свои винтики и указывает на гаражи*", " "
            };
            _choices = new string[]
            {
                "здравствуйте 👋👋", "здравствуйте 👋👋", 
                "извините, вы не знаете кто может мне помочь понять всех вас?",  "что с вами?", 
                "эм.. Ладно.. Спасибо!!!", "..."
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
            NPCMemory.SetFlag("TalkedToNPC7", true);
        }
    }
}