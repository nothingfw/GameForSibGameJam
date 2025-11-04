using Godot;

public partial class Main : Node2D
{
    private Label _dialogueLabel;

    public static bool IsDialogActive;
    private string[] _dialogues = {};
    private string[] _choices = {};
    private int[] _indexChoices = {};
    private Sprite2D _sprite;
    private Sprite2D _sprite2;
    private Texture2D[] _textures1;
    private Texture2D[] _textures2;

    private Label _button0;
    private Label _button1;
    private Label _name;

    private Button _choiceButton0;
    private Button _choiceButton1;

    private int _currentIndex;
    private int _currentChoiceIndex;
    private int _currentIndexTexture;
    private bool _isChoiceActive;
    private bool _showingChoiceResponse;
    private string _selectedChoiceText = "";

    public override void _Ready()
    {
        _choiceButton0 = GetNode<Button>("CanvasLayer/ColorRect/Button");
        _choiceButton1 = GetNode<Button>("CanvasLayer/ColorRect/Button2");
        _sprite = GetNode<Sprite2D>("CanvasLayer/Sprite2D");
        _sprite2 = GetNode<Sprite2D>("CanvasLayer/Sprite2D2");
        _dialogueLabel = GetNode<Label>("CanvasLayer/ColorRect/Label");
        _name = GetNode<Label>("CanvasLayer/ColorRect/Label2");

        _button0 = GetNode<Label>("CanvasLayer/ColorRect/Button/Label");
        _button1 = GetNode<Label>("CanvasLayer/ColorRect/Button2/Label");

        GetNode<ColorRect>("CanvasLayer/ColorRect").ZIndex = 100;
        _sprite.ZIndex = 99;
        _sprite2.ZIndex = 99;

        _choiceButton0.Visible = false;
        _choiceButton1.Visible = false;

        _choiceButton0.Pressed += () => OnChoiceSelected(0);
        _choiceButton1.Pressed += () => OnChoiceSelected(1);
        ShowDialogue();
    }

    public override void _Input(InputEvent @event)
    {
        if (_dialogues.Length == 0)
            QueueFree();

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
            // _currentIndexTexture++;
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
        _name.Text = "npc";
        _dialogueLabel.Text = _dialogues[_currentIndex];

        if (_textures1 != null && _textures1.Length > _currentIndex)
            _sprite.Texture = _textures1[_currentIndexTexture];

        if (_textures2 != null && _textures2.Length > _currentIndex)
            _sprite2.Texture = _textures2[_currentIndexTexture];
    }

    private void ShowChoice()
    {
        _isChoiceActive = true;

        _choiceButton0.Visible = true;
        _choiceButton1.Visible = true;

        _button0.Text = _choices[_currentChoiceIndex * 2];
        _button1.Text = _choices[_currentChoiceIndex * 2 + 1];
    }

    private void OnChoiceSelected(int choiceIndex)
    {
        _isChoiceActive = false;

        _choiceButton0.Visible = false;
        _choiceButton1.Visible = false;

        _selectedChoiceText = choiceIndex == 0
            ? _choices[_currentChoiceIndex * 2]
            : _choices[_currentChoiceIndex * 2 + 1];

        // _currentIndexTexture++;

        _name.Text = "Главный герой";
        _dialogueLabel.Text = _selectedChoiceText;
        _showingChoiceResponse = true;

        if (_textures1 != null && _textures1.Length > _currentIndexTexture)
            _sprite.Texture = _textures1[_currentIndexTexture];

        if (_textures2 != null && _textures2.Length > _currentIndexTexture)
            _sprite2.Texture = _textures2[_currentIndexTexture];

        _currentChoiceIndex++;
    }

    public void SetDialogues(string[] lines, Texture2D[] textures1, Texture2D[] textures2, string[] choices, int[] indexChoices)
    {
        _dialogues = lines;
        _textures1 = textures1 ?? new Texture2D[0];
        _textures2 = textures2 ?? new Texture2D[0];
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
