using Godot;
public partial class Main : Node2D
{
	private Label _dialogueLabel;

	public static bool IsDialogActive = false;
	private string [] _dialogues = {};

	private int _currentIndex;

	public override void _Ready()
	{
		_dialogueLabel = GetNode<Label>("CanvasLayer/ColorRect/Label");
		GetNode<ColorRect>("CanvasLayer/ColorRect").ZIndex = 100;
		GetNode<Sprite2D>("Sprite2D").ZIndex = 99;
		ShowDialogue();
		
	}
	
	public override void _Input(InputEvent @event)
	{
		if (_dialogues.Length == 0) QueueFree();

		if (@event.IsActionPressed("ui_accept"))
		{
			_currentIndex++;
			GD.Print($"Нажат Space. Вот текущий индекс: {_currentIndex}");
			if (_currentIndex < _dialogues.Length)
				ShowDialogue();
			else
			{
				IsDialogActive = false;
				QueueFree();
			}
		}
	}
	private void ShowDialogue()
	{
		_dialogueLabel.Text = _dialogues[_currentIndex];
	}
	public void SetDialogues(string[] lines)
	{
		_dialogues = lines;
		_currentIndex = 0;
		IsDialogActive = true;
	}
}
