using Godot;
using System;

public partial class GameMenu : Node2D
{
	private Label _text;
	private ColorRect _menu;
	private Button _exit;
	public override void _Ready()
	{
		
		_text.GetNode<Label>("CanvasLayer/ColorRect/Label");
		_text.ZIndex = 99;
		_menu.GetNode<ColorRect>("CanvasLayer/ColorRect");
		_menu.ZIndex = 98;
		_exit.GetNode<Button>("CanvasLayer/ColorRect/Button");
		_exit.ZIndex = 98;
	}

	private void _closed_game()
	{
		GetTree().Quit();
	}
}
