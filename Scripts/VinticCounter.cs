using Godot;

public partial class VinticCounter : Label
{
	private int _lastCount = -1; // запоминаем предыдущее значение

	public override void _Ready()
	{
		Text = "Винтики: 0/6";
		GD.Print("VinticCounter инициализирован");
	}

	public override void _Process(double delta)
	{
		int count = 0;
		
		// Тихо считаем без сообщений
		if (Vintic.Vintic5) count++;
		if (Vintic.Vintic7) count++;
		if (Vintic.Vintic8) count++;
		if (Vintic.Vintic11) count++;
		if (Vintic.Vintic12) count++;
		if (Vintic.Vintic14) count++;
		
		// Выводим сообщение только когда счетчик ИЗМЕНИЛСЯ
		if (count != _lastCount)
		{
			GD.Print($"Счетчик обновлен: {count}/6");
			_lastCount = count;
			
			// Выводим какие именно винтики найдены
			if (count > 0)
			{
				string foundVintics = "";
				if (Vintic.Vintic5) foundVintics += "V5 ";
				if (Vintic.Vintic7) foundVintics += "V7 ";
				if (Vintic.Vintic8) foundVintics += "V8 ";
				if (Vintic.Vintic11) foundVintics += "V11 ";
				if (Vintic.Vintic12) foundVintics += "V12 ";
				if (Vintic.Vintic14) foundVintics += "V14 ";
				GD.Print($"Найдены: {foundVintics}");
			}
		}
		
		Text = $"Винтики: {count}/6";
	}
}
