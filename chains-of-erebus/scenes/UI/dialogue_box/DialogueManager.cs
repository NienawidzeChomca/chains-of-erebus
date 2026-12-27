using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

public partial class DialogueManager : CanvasLayer
{
	public static DialogueManager Instance { get; private set; }
	
	// UI nodes 
	[Export] private Control _dialogueBox;
	[Export] private ScrollContainer _dialogueScrollContainer;
	[Export] private Label _speakerLabel;
	[Export] private Label _dialogueText;
	[Export] private ScrollContainer _choicesScrollContainer;
	[Export] private VBoxContainer _choicesContainer;

	public bool IsDialogueActive = false;

	private DialogueNode _currentNode;
	private Dictionary<string, DialogueNode> _dialogueNodes = new Dictionary<string, DialogueNode>();
	private GlobalFlags _flags;
	// tween for typewriter effect
	private Tween _typingTween;

	public override void _Ready()
	{
		Instance = this;
		_dialogueBox.Hide();
		_flags = GetNode<GlobalFlags>("/root/GlobalFlags");
	}

	public void StartDialogue(string jsonDialoguePath)
	{
		GD.Print($"dialogue start called '{jsonDialoguePath}'");
		if (IsDialogueActive) return;

		IsDialogueActive = true;

		if (!FileAccess.FileExists(jsonDialoguePath))
		{
			GD.PrintErr("could not find dialogue :(");
			return;
		}

		using var file = FileAccess.Open(jsonDialoguePath, FileAccess.ModeFlags.Read);
		string json = file.GetAsText();
		var dialogueData = JsonSerializer.Deserialize<DialogueData>(json);

		_dialogueNodes = dialogueData.Nodes.ToDictionary(node => node.Id, node => node);

		string startNode = dialogueData.Conversations?
			.FirstOrDefault(c => ConditionsFulfilled(c.RequiredFlags, c.ForbiddenFlags))?.StartNode ?? "start";

		IsDialogueActive = true;
		_dialogueBox.Show();
		ShowText(startNode);
		
	}

	private bool ConditionsFulfilled(List<string> requiredFlags, List<string> forbiddenFlags)
	{
		bool hasAllRequired = requiredFlags == null || requiredFlags.All(requiredFlag => _flags.PlayerFlags.Contains(requiredFlag));
		bool hasAnyForbidden = forbiddenFlags != null && forbiddenFlags.Any(forbiddenFlag => _flags.PlayerFlags.Contains(forbiddenFlag));

		return hasAllRequired && !hasAnyForbidden;
	}

	private void ShowText(string nodeId)
	{
		if (string.IsNullOrEmpty(nodeId))
		{
			EndDialogue();
			return;
		}
		_currentNode = _dialogueNodes[nodeId];

		if (!string.IsNullOrEmpty(_currentNode.SetFlag))
		{
			_flags.PlayerFlags.Add(_currentNode.SetFlag);
		}
		
		_speakerLabel.Text = _currentNode.Speaker;
		_dialogueText.Text = _currentNode.Text;
		
		foreach (var child in _choicesContainer.GetChildren())
		{
			child.QueueFree();
		}

		var availableChoices = _currentNode.Choices?
			.Where(choice => ConditionsFulfilled(choice.RequiredFlags, choice.ForbiddenFlags))
			.ToList();

		if (availableChoices != null && availableChoices.Count > 0)
		{
			foreach (var choice in availableChoices)
			{
				var button = new Button();
				button.Text = choice.Text;
				button.Pressed += () =>
				{
					if (!string.IsNullOrEmpty(choice.SetFlag))
					{
						_flags.PlayerFlags.Add(choice.SetFlag);
					}
					ShowText(choice.Next);
				};
				_choicesContainer.AddChild(button);
			}
			_choicesScrollContainer.Show();
			_dialogueScrollContainer.Hide();
		}
		else
		{
			_choicesScrollContainer.Hide();
			_dialogueScrollContainer.Show();	
			
			StartTypewriterEffect(_dialogueText.Text);
		}

	}

	private void StartTypewriterEffect(string text)
	{
		_dialogueText.VisibleCharacters = 0;
		float duration = text.Length / 25;

		_typingTween = CreateTween();
		_typingTween.TweenProperty(_dialogueText, "visible_characters", text.Length, duration);
	}

	private bool IsTyping()
	{
		if (_typingTween != null && _typingTween.IsRunning())
		{
			return true;
		}

		return false;
	}

	private void SkipTypewriter()
	{
		_typingTween?.Kill();
		_dialogueText.VisibleCharacters = -1;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!IsDialogueActive || _currentNode == null) return;

		if (@event.IsActionPressed("interact"))
		{
			if (_currentNode.Choices != null && _currentNode.Choices.Count > 0) return;
			if (IsTyping())
			{
				GetViewport().SetInputAsHandled();
				SkipTypewriter();
				return;
			}
			
			GetViewport().SetInputAsHandled();
			ShowText(_currentNode.Next);
		}
	}

	private void EndDialogue()
	{
		_typingTween?.Kill();
		_dialogueText.VisibleCharacters = -1;
		IsDialogueActive = false;
		_dialogueBox.Hide();
		_dialogueNodes.Clear();
		_currentNode = null;
	}
	
	// Dialogue classes
	
	public class DialogueData
	{
		[JsonPropertyName("conversation_id")] public string ConversationId { get; set; }
		
		[JsonPropertyName("conversations")] public List<ConversationData> Conversations { get; set; }
		
		[JsonPropertyName("nodes")] public List<DialogueNode> Nodes { get; set; }
	}

	public class DialogueNode
	{
		[JsonPropertyName("id")] public string Id { get; set; }
		
		[JsonPropertyName("speaker")] public string Speaker { get; set; }
		
		[JsonPropertyName("text")] public string Text { get; set; }
		
		[JsonPropertyName("choices")] public List<DialogueChoice> Choices { get; set; }
		
		[JsonPropertyName("next")] public string Next { get; set; }
		
		[JsonPropertyName("set_flag")] public string SetFlag { get; set; }
	}

	public class DialogueChoice
	{
		[JsonPropertyName("text")] public string Text { get; set; }
		
		[JsonPropertyName("next")] public string Next { get; set; }
		
		[JsonPropertyName("required_flags")] public List<string> RequiredFlags { get; set; }
		
		[JsonPropertyName("forbidden_flags")] public List<string> ForbiddenFlags { get; set; }
		
		[JsonPropertyName("set_flag")] public string SetFlag { get; set; }
	}

	public class ConversationData
	{
		[JsonPropertyName("start_node")] public string StartNode { get; set; }
		
		[JsonPropertyName("required_flags")] public List<string> RequiredFlags { get; set; }
		
		[JsonPropertyName("forbidden_flags")] public List<string> ForbiddenFlags { get; set; }
	}
}
