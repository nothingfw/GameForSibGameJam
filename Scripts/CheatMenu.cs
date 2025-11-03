using Godot;
using System;

public partial class CheatMenu : Node
{
    private void _getButton0()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location0.tscn");
        GameManager.CurrentScene = 0;
    }
    private void _getButton1()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location1.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(1825, 530);
        GameManager.CurrentScene = 1;
    }
    private void _getButton2()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location2.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(70, 920);
        GameManager.CurrentScene = 2;
    }
    private void _getButton3()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location3.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(80, 625);
        GameManager.CurrentScene = 3;
    }
    private void _getButton4()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location4.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(62, 960);
        GameManager.CurrentScene = 4;
    }
}
