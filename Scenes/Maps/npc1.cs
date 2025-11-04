using Godot;

public partial class npc1 : Area2D
{
	[Export] private Texture2D[] _npcTextures1;
	[Export] private Texture2D[] _npcTextures2;
	private int[] _indexChoices = {0,1,2,3,4};
	private bool _playerInRange;
	private string[] _dialogues;
	private string[] _choices;

	public override void _Ready()
	{
			_dialogues = new string[]
			{
				" ", " ",
				"ты принес винтики?", "тогда открою тебе правду... Во всех этих словах нет смысла!",
				"да", " "
			};
			_choices = new string[]
			{
				"здравствуйте", "здравствуйте",
				"вы можете объяснить что тут происходит?", "что происходит?",
				"да, у меня есть все!", "да!",
				"ЧТО???", "вы все просто прикалывались??",
				"ЩщщЩщЩЩЩЩЩЩЩЩщщщ!!!!!!!!! 🤬", "ЩщщЩщЩЩЩЩЩЩЩЩщщщ!!!!!!!!! 🤬"
			};
		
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
			int vinticCount = GetVinticCount();
			
			if (vinticCount < 6)
			{
				GD.Print($"Нужно больше винтиков! Сейчас: {vinticCount}/6");
				ShowNeedMoreVinticsMessage();
				return;
			}
			
			var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/Main.tscn");
			var dialogue = packedScene.Instantiate<Main>();
			dialogue.SetDialogues(_dialogues, _npcTextures1, _npcTextures2, _choices, _indexChoices);
			GetTree().Root.AddChild(dialogue);
			NPCMemory.SetFlag("TalkedToNPC1", true);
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
		var message = new Label();
		message.Text = $"Нужно больше винтиков! ({GetVinticCount()}/6)";
		message.Position = new Vector2(100, 100);
		message.Modulate = Colors.Red;
		
		GetTree().Root.AddChild(message);
		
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
