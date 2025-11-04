using Godot;

public partial class BackgroundMusic : AudioStreamPlayer2D
{
	public override void _Ready()
	{
		Finished += OnFinished;
	}

	private void OnFinished()
	{
		Play();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("volume_up"))
		{
			VolumeDb += 5.0f; // Громче
			GD.Print($"Громкость: {VolumeDb} dB");
		}
		
		if (@event.IsActionPressed("volume_down"))
		{
			VolumeDb -= 5.0f; // Тише
			GD.Print($"Громкость: {VolumeDb} dB");
		}
		
		if (@event.IsActionPressed("mute"))
		{
			VolumeDb = 0.0f; // Выкл звук
			GD.Print("Звук выключен");
		}
	}
}
