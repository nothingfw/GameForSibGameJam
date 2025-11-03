using Godot;

public partial class Main : Node2D
{
    private Label _dialogueLabel;

    public static bool IsDialogActive;
    private string[] _dialogues = {};
    private string[] _choices = {};
    private int[] _indexChoices = {};
    private Sprite2D _sprite;
    private Texture2D[] _textures;

    private Label _button0;
    private Label _button1;

    private int _currentIndex;
    private int _currentChoiceIndex;
    private int _currentIndexTexture;
    private bool _isChoiceActive;
    private bool _showingChoiceResponse;
    private string _selectedChoiceText = "";

    public override void _Ready()
    {
        _button0 = GetNode<Label>("CanvasLayer/ColorRect/Button/Label");
        _button1 = GetNode<Label>("CanvasLayer/ColorRect/Button2/Label");
        _sprite = GetNode<Sprite2D>("CanvasLayer/Sprite2D");
        _dialogueLabel = GetNode<Label>("CanvasLayer/ColorRect/Label");

        GetNode<ColorRect>("CanvasLayer/ColorRect").ZIndex = 100;
        _sprite.ZIndex = 99;

        GetNode<Button>("CanvasLayer/ColorRect/Button").Visible = false;
        GetNode<Button>("CanvasLayer/ColorRect/Button2").Visible = false;

        ShowDialogue();
    }

    public override void _Input(InputEvent @event)
    {
        if (_dialogues.Length == 0) QueueFree();

        if (_isChoiceActive)
            return;

        if (@event.IsActionPressed("ui_accept"))
        {
            if (_showingChoiceResponse)
            {
                _showingChoiceResponse = false;
                _currentIndex++;
                _currentIndexTexture++;
                ShowDialogue();
                return;
            }

            if (_indexChoices != null &&
                _currentChoiceIndex < _indexChoices.Length &&
                _currentIndex == _indexChoices[_currentChoiceIndex])
            {
                ShowChoice();
                return;
            }

            _currentIndex++;
            _currentIndexTexture++;
            if (_currentIndex < _dialogues.Length)
                ShowDialogue();
            else
            {
                IsDialogActive = false;
                QueueFree();
            }
        }
    }

    private void ShowDialogue()
    {
        _dialogueLabel.Text = _dialogues[_currentIndex];
        if (_textures != null && _textures.Length > _currentIndex)
            _sprite.Texture = _textures[_currentIndexTexture];
    }

    private void ShowChoice()
    {
        _isChoiceActive = true;

        var button0 = GetNode<Button>("CanvasLayer/ColorRect/Button");
        var button1 = GetNode<Button>("CanvasLayer/ColorRect/Button2");

        button0.Visible = true;
        button1.Visible = true;

        _button0.Text = _choices[_currentChoiceIndex * 2];
        _button1.Text = _choices[_currentChoiceIndex * 2 + 1];

        button0.Pressed += () => OnChoiceSelected(0);
        button1.Pressed += () => OnChoiceSelected(1);
    }

    private void OnChoiceSelected(int choiceIndex)
    {
        _isChoiceActive = false;

        var button0 = GetNode<Button>("CanvasLayer/ColorRect/Button");
        var button1 = GetNode<Button>("CanvasLayer/ColorRect/Button2");

        button0.Visible = false;
        button1.Visible = false;

        _selectedChoiceText = choiceIndex == 0
            ? _choices[_currentChoiceIndex * 2]
            : _choices[_currentChoiceIndex * 2 + 1]; 
        
        
        _currentIndexTexture++;


        _sprite.Texture = _textures[_currentIndexTexture];
        _dialogueLabel.Text = _selectedChoiceText;
        _showingChoiceResponse = true;

        
        _currentChoiceIndex++;
    }

    public void SetDialogues(string[] lines, Texture2D[] textures, string[] choices, int[] indexChoices)
    {
        _dialogues = lines;
        _textures = textures ?? new Texture2D[0];
        _choices = choices ?? new string[0];
        _indexChoices = indexChoices ?? new int[0];
        _currentIndex = 0;
        _currentIndexTexture = 0;
        _currentChoiceIndex = 0;
        _isChoiceActive = false;
        _showingChoiceResponse = false;
        IsDialogActive = true;
    }
}
