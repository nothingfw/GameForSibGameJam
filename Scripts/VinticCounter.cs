using Godot;

public partial class VinticCounter : Label
{
	public override void _Ready()
	{
		Text = "Винтики: 0/6";
		GD.Print("VinticCounter инициализирован");
	}

	public override void _Process(double delta)
	{
		int count = 0;
		
		// Подробная отладка каждого винтика
		if (Vintic.Vintic5) { count++; GD.Print("Vintic5: найден"); }
		if (Vintic.Vintic7) { count++; GD.Print("Vintic7: найден"); }
		if (Vintic.Vintic8) { count++; GD.Print("Vintic8: найден"); }
		if (Vintic.Vintic11) { count++; GD.Print("Vintic11: найден"); }
		if (Vintic.Vintic12) { count++; GD.Print("Vintic12: найден"); }
		if (Vintic.Vintic14) { count++; GD.Print("Vintic14: найден"); }
		
		string newText = $"Винтики: {count}/6";
		
		// Логируем только если счетчик изменился
		if (Text != newText)
		{
			GD.Print($"Счетчик обновлен: {newText}");
			Text = newText;
		}
	}
}
