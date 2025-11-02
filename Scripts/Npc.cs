using Godot;

public partial class Npc : Node2D
{
    private bool _dialogueActive;
    private bool _playerInRange;
    [Signal] public delegate void DialogueTriggeredEventHandler();

    public override void _Ready()
    {
        GetNode<Area2D>("Area2D").BodyEntered += OnBodyEntered;
        GetNode<Area2D>("Area2D").BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("player"))
        {
            GD.Print("Игрок зашёл в триггер");
            _playerInRange = true;
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body.IsInGroup("player"))
        {
            GD.Print("Игрок вышел из триггера");
            _playerInRange = false;
        }
    }

    public void _on_Main_Dialogue_Unactive()
    {
        _dialogueActive = false;
    }

    public override void _Process(double delta)
    {
        if (_dialogueActive == false && _playerInRange && Input.IsActionJustPressed("interact"))
        {
            GD.Print("Нажата Е в тригере!");
            EmitSignal("DialogueTriggered");
            _dialogueActive = true;
        }
        else if (_dialogueActive && Input.IsActionJustPressed("interact"))
            GD.Print("Сейчас активен диалог!");
        else if (Input.IsActionJustPressed("interact"))
            GD.Print("Нажата Е вне тригера!");
    }
}