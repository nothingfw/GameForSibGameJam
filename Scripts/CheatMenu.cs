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
        GameManager.PlayerSpawnPosition = new Vector2(97, 913);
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
    private void _getButton5()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location5.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(0,0);
        GameManager.CurrentScene = 5;
    } 
    private void _getButton6()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location6.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(125, 543);
        GameManager.CurrentScene = 6;
    } 
    private void _getButton7()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location7.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(0,0);
        GameManager.CurrentScene = 7;
    } 
    private void _getButton8()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location8.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(0,0);
        GameManager.CurrentScene = 8;
    } 
    private void _getButton9()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location9.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(951, 942);
        GameManager.CurrentScene = 9;
    } 
    private void _getButton10()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location10.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(503, 587);
        GameManager.CurrentScene = 10;
    } 
    private void _getButton11()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location11.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(0,0);
        GameManager.CurrentScene = 11;
    } 
    private void _getButton12()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location12.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(0,0);
        GameManager.CurrentScene = 12;
    } 
    private void _getButton13()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location13.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(1157, 726);
        GameManager.CurrentScene = 13;
    } 
    private void _getButton14()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location14.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(0,0);
        GameManager.CurrentScene = 14;
    }
    private void _getButton15()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Maps/Location15.tscn");
        GameManager.PlayerSpawnPosition = new Vector2(97, 913);
        GameManager.CurrentScene = 15;
    }
}
