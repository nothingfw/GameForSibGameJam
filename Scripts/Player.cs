using Godot;

public partial class Player : CharacterBody2D
{
    private bool _dialogueActive;
    [Export] public int speed = 500;
    
    public override void _Ready()
    {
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

            Velocity = velocity.Normalized() * speed;
            MoveAndSlide();
        }
    }
    
     public void _on_Main_Dialogue_Unactive()
     {
         _dialogueActive = false;
     }
}