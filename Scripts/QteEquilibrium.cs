using Godot;
using System;
using System.Collections.Generic;

public partial class QteEquilibrium : Node2D
{
    private Label _label;
    private Timer _timer;
    private ColorRect _overlay;

    private Key[] _possibleKeys = { Key.W, Key.A, Key.S, Key.D };
    private Queue<Key> _sequence = new();
    private Key _currentKey = Key.None;
    private int _successCount = 0;

    private Random _rng = new Random();

    public override void _Ready()
    {
        _label = GetNode<Label>("CanvasLayer/Label");
        _overlay = GetNode<ColorRect>("CanvasLayer/ColorRect");
        _timer = GetNode<Timer>("Timer");
        _timer.Timeout += OnTimeout;
    }

    public void StartQTE()
    {
        Main.IsDialogActive = true;
        _successCount = 0;
        _sequence.Clear();

        for (int i = 0; i < 3; i++)
            _sequence.Enqueue(_possibleKeys[_rng.Next(0, _possibleKeys.Length)]);

        _timer.WaitTime = 3f;
        _timer.Start();
        NextKey();
    }

    public override void _Input(InputEvent @event)
    {
        if (!Main.IsDialogActive || _currentKey == Key.None) 
            return;

        if (@event is InputEventKey keyEvent && keyEvent.Pressed)
        {
            if (keyEvent.Keycode == _currentKey)
            {
                GD.Print($"Успешно нажата {_currentKey}");
                _successCount++;

                if (_sequence.Count > 0)
                    NextKey();
                else
                    EndQTE(true);
            }
            else
            {
                GD.Print($"Неверная клавиша: {keyEvent.Keycode}, ожидалась {_currentKey}");
                EndQTE(false);
            }
        }
    }

    private void NextKey()
    {
        _currentKey = _sequence.Dequeue();

        _label.Position = new Vector2(
            _rng.Next(100, 1600),
            _rng.Next(75, 750)
        );
        
        _label.Text = _currentKey.ToString().ToUpper();
        _label.Visible = true;
    }

    private void EndQTE(bool success)
    {
        Main.IsDialogActive = false;
        _label.Visible = false;
        _timer.Stop();
        _currentKey = Key.None;

        if (success)
        {
            GD.Print("QTE успешно завершён!");
        }
        else
        {
            GD.Print("QTE провален! Перезагрузка сцены");
            GetTree().ReloadCurrentScene();
        }

        QueueFree();
    }

    private void OnTimeout()
    {
        if (Main.IsDialogActive)
            EndQTE(false);
    }
}
