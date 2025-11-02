using Godot;
public partial class Main : Node2D
{
	private Label _dialogueLabel;
	private ColorRect _colorRect;
	private Sprite2D _sprite2D;

	private string [] _dialogues = 
	{
		"Это ж я!",
		"Ну да ладно...",
		"(конец демо)"
	};

	private int _currentIndex = 0;

	[Signal] public delegate void DialogueUnactiveEventHandler();
		
	public override void _Ready()
	{
		_dialogueLabel = GetNode<Label>("CanvasLayer/ColorRect/Label");
		_colorRect = GetNode<ColorRect>("CanvasLayer/ColorRect");
		_sprite2D = GetNode<Sprite2D>("Sprite2D");
		ShowDialogue();
	}

	public void _on_Npc_DialogueTriggered()
	{
		_colorRect.Visible = true;
		_sprite2D.Visible = true;
		_currentIndex = 0;
	}

	public override void _Input(InputEvent @event)
	{
		if (_colorRect.Visible && @event.IsActionPressed("ui_accept"))
		{
			_currentIndex++;
			GD.Print($"Нажат Space. Вот текущий индекс: {_currentIndex}");
			if (_currentIndex < _dialogues.Length)
				ShowDialogue();
			else
			{
				_colorRect.Visible = false;
				_sprite2D.Visible = false;
				EmitSignal("DialogueUnactive");
			}
		}
	}

	private void ShowDialogue()
	{
		_dialogueLabel.Text = _dialogues[_currentIndex];
	}
}
