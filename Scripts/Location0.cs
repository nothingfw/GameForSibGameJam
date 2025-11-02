using Godot;

public partial class Location0 : Node2D
{
    private CharacterBody2D _player;
    
    
    public override void _Ready()
    {
        _player = GetNode<CharacterBody2D>("Player");
    }
}

