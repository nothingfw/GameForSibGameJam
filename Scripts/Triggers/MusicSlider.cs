using Godot;

public partial class MusicSlider : HSlider
{
	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_settings"))
		{
			// Создаем контейнер
			var container = new Panel();
			container.Size = new Vector2(300, 100);
			container.Position = new Vector2(100, 100);
			
			// Создаем слайдер
			var slider = new HSlider();
			slider.MinValue = 0;
			slider.MaxValue = 100;
			slider.Value = 50;
			slider.Size = new Vector2(200, 20);
			slider.Position = new Vector2(50, 40);
			
			// Создаем текст
			var label = new Label();
			label.Text = "Громкость музыки";
			label.Position = new Vector2(50, 10);
			
			slider.ValueChanged += (value) => {
				GetNode<AudioStreamPlayer>("/root/BackgroundMusic").VolumeDb = (float)value - 80.0f;
			};
			
			container.AddChild(label);
			container.AddChild(slider);
			AddChild(container);
			
			GD.Print("Слайдер создан!");
		}
	}
}
