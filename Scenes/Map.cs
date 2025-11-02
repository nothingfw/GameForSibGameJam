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
	}
}
