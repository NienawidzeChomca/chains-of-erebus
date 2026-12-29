using Godot;
using System;
using System.Threading.Tasks;

public partial class DialogueArea : Node2D
{
    // dialogue file
    [Export(PropertyHint.File, "*.json")] public string Dialogue;

    private bool _playerInRange = false;
    private Interactable _interactable;

    public override void _Ready()
    {
        _interactable = GetNode<Interactable>("Interactable");
        _interactable.Interact = StartDialogue;
    }

    private Task StartDialogue()
    {
        if (DialogueManager.Instance.IsDialogueActive) return Task.CompletedTask;
        GetViewport().SetInputAsHandled();
        DialogueManager.Instance.StartDialogue(Dialogue);
        
        return Task.CompletedTask;
    }
    
}
