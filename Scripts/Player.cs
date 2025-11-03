using Godot;

public partial class Player : CharacterBody2D
{
    private bool _dialogueActive;
    [Export] public int Speed = 500;
    public static Label HintLabel;
    public override void _Ready()
    {
        HintLabel = GetNode<Label>("Label");
        HintLabel.Visible = false;
        HintLabel.ZIndex = 1;
        var sprite = GetNode<Sprite2D>("Sprite2D");
        sprite.ZIndex = 1;
        
        if (GameManager.PlayerSpawnPosition != Vector2.Zero)
        {
            GlobalPosition = GameManager.PlayerSpawnPosition;
            GD.Print($"Игрок заспавнен в {GlobalPosition}");
            GameManager.PlayerSpawnPosition = Vector2.Zero;
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        if (Main.IsDialogActive == false)
        {
            Vector2 velocity = new Vector2();

            if (Input.IsActionPressed("ui_right"))
                velocity.X += 1;
            if (Input.IsActionPressed("ui_left"))
                velocity.X -= 1;
            if (Input.IsActionPressed("ui_down"))
                velocity.Y += 1;
            if (Input.IsActionPressed("ui_up"))
                velocity.Y -= 1;

            Velocity = velocity.Normalized() * Speed;
            MoveAndSlide();
        }
    }
    
    public static void ShowHint(string text)
    {
        HintLabel.Text = text;
        HintLabel.Visible = true;
    }

    public static void HideHint()
    {
        HintLabel.Visible = false;
    }
}