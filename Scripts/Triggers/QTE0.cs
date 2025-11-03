using Godot;
using System;

public partial class QTE0 : Area2D
{
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body.IsInGroup("player"))
		{
			var packedScene = ResourceLoader.Load<PackedScene>("res://Scenes/qte_equilibrium.tscn");
			var qte = packedScene.Instantiate<Node2D>();
			GetTree().Root.AddChild(qte);
			qte.CallDeferred("StartQTE");
			GD.Print("Запуск QTE");

			Main.IsDialogActive = true;
			QueueFree();
		}
	}
}
