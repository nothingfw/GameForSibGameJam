using Godot;

public partial class Player : CharacterBody2D
{
    private bool _dialogueActive;
    [Export] public int speed = 250;
    public override void _PhysicsProcess(double delta)
    {
        if (_dialogueActive == false)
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

    public void _on_Npc_Dialogue_Triggered()
    {
        _dialogueActive = true;
    }
    
    public void _on_Main_Dialogue_Unactive()
    {
        _dialogueActive = false;
    }
}