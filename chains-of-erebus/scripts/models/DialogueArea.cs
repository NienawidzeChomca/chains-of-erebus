using Godot;
using System;

public partial class DialogueArea : Area2D
{
    // dialogue file
    [Export(PropertyHint.File, "*.json")] public string Dialogue;

    private bool _playerInRange = false;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }
    
    
    public override void _Input(InputEvent @event)
    {
        if (DialogueManager.Instance.IsDialogueActive) return;
        if (_playerInRange && @event.IsActionPressed("interact"))
        {
            GetViewport().SetInputAsHandled();
            DialogueManager.Instance.StartDialogue(Dialogue);
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            _playerInRange = true;
            GD.Print("player in range for dialogue");
        }
    }

    private void OnBodyExited(Node body)
    {
        if (body is Player)
        {
            _playerInRange = false;
            GD.Print("player not in range for dialogue");
        }
    }
}
