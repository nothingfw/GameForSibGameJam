using Godot;

public partial class npc1 : Area2D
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
			// Проверяем количество собранных винтиков
			int vinticCount = GetVinticCount();
			
			if (vinticCount < 6)
			{
				// Показываем сообщение, что нужно больше винтиков
				GD.Print($"Нужно больше винтиков! Сейчас: {vinticCount}/6");
				ShowNeedMoreVinticsMessage();
				return;
			}
			
			// Если винтиков достаточно - запускаем диалог
			var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/Main.tscn");
			var dialogue = packedScene.Instantiate<Main>();
			dialogue.SetDialogues(_dialogues, _npcTextures1, _npcTextures2, _choices, _indexChoices);
			GetTree().Root.AddChild(dialogue);
		}
	}

	private int GetVinticCount()
	{
		int count = 0;
		if (Vintic.Vintic5) count++;
		if (Vintic.Vintic7) count++;
		if (Vintic.Vintic8) count++;
		if (Vintic.Vintic11) count++;
		if (Vintic.Vintic12) count++;
		if (Vintic.Vintic14) count++;
		return count;
	}

	private void ShowNeedMoreVinticsMessage()
	{
		// Можно показать всплывающее сообщение
		var message = new Label();
		message.Text = $"Нужно больше винтиков! ({GetVinticCount()}/6)";
		message.Position = new Vector2(100, 100);
		message.Modulate = Colors.Red;
		
		GetTree().Root.AddChild(message);
		
		// Автоматически удаляем сообщение через 2 секунды
		var timer = new Timer();
		timer.WaitTime = 2.0f;
		timer.OneShot = true;
		timer.Timeout += () => 
		{
			message.QueueFree();
			timer.QueueFree();
		};
		AddChild(timer);
		timer.Start();
	}
}
