using Godot;

public partial class Vintic11 : Area2D
{
	[Export] private Texture2D[] _npcTextures1;
	[Export] private Texture2D[] _npcTextures2;
	private int[] _indexChoices = null;
	private bool _playerInRange;
	private string[] _dialogues =
	{
        "Винтик!"
	};
	private string[] _choices =
	{
        "Винтик!"
	};

	public override void _Ready()
	{
		// Проверяем, не собран ли уже винтик
		if (Vintic.IsVinticCollected("Vintic11"))
		{
			QueueFree(); // Удаляем винтик, если уже собран
			return;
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
			// Устанавливаем флаг, что винтик собран
			Vintic.SetVinticCollected("Vintic11", true);
			
			// Создаем диалог
			var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/Main.tscn");
			var dialogue = packedScene.Instantiate<Main>();
			dialogue.SetDialogues(_dialogues, _npcTextures1, _npcTextures2, _choices, _indexChoices);
			GetTree().Root.AddChild(dialogue);
			
			// Убираем подсказку и удаляем винтик
			Player.HideHint();
			QueueFree();
		}
	}
}
