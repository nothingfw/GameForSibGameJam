using Godot;

public partial class Map : Node2D
{
	private Sprite2D _icon;
	
	public override void _Ready()
	{
		var sprite = GetNode<Sprite2D>("Sprite2D");
		var icon = GetNode<Sprite2D>("Icon");
		sprite.ZIndex = 2;
		icon.ZIndex = 3;
		
		GD.Print("Карта открыта!");
		Main.IsDialogActive = true;
		_icon = GetNode<Sprite2D>("Icon");
		if (GameManager.CurrentScene < 3)
			_icon.Position = new Vector2(230, 330);
		else if (GameManager.CurrentScene is >= 3 and <= 4)
			_icon.Position = new Vector2(343, 587);
		else if (GameManager.CurrentScene is >= 5 and <= 6)
			_icon.Position = new Vector2(808, 470);
		else if (GameManager.CurrentScene == 9 || GameManager.CurrentScene == 7)
			_icon.Position = new Vector2(963, 753);
		else if (GameManager.CurrentScene is >= 11 and <= 13)
			_icon.Position = new Vector2(1252, 833);
		else if (GameManager.CurrentScene == 8 || GameManager.CurrentScene == 12 || GameManager.CurrentScene == 10)
			_icon.Position = new Vector2(1263, 571);
		else if (GameManager.CurrentScene is >= 14 and <= 99)
			_icon.Position = new Vector2(1708, 488);
	}
}
