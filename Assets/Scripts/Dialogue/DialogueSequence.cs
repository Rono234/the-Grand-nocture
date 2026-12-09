using System;
using System.Collections.Generic;
using GrandNocturne.Progression;
using UnityEngine;

namespace GrandNocturne.Dialogue
{
    [CreateAssetMenu(fileName = "DialogueSequence", menuName = "The Grand Nocturne/Dialogue Sequence")]
    public sealed class DialogueSequence : ScriptableObject
    {
        [SerializeField] private string dialogueId = "dialogue.sequence";
        [SerializeField] private List<DialogueEntry> entries = new();

        public string DialogueId => dialogueId;
        public IReadOnlyList<DialogueEntry> Entries => entries;
    }

    [Serializable]
    public sealed class DialogueEntry
    {
        [Header("Presentation")]
        [SerializeField] private bool narration;
        [SerializeField] private string speakerName;
        [SerializeField, TextArea(3, 8)] private string text;
        [SerializeField] private Sprite portrait;
        [SerializeField] private Color speakerNameColor = Color.white;

        [Header("Flow")]
        [Tooltip("-1 continues sequentially. -2 ends the dialogue.")]
        [SerializeField] private int nextEntryIndex = -1;
        [SerializeField] private List<DialogueChoice> choices = new();

        [Header("Event Hook")]
        [Tooltip("Optional ID raised when this entry is completed.")]
        [SerializeField] private string completionEventId;

        public bool IsNarration => narration;
        public string SpeakerName => speakerName;
        public string Text => text;
        public Sprite Portrait => portrait;
        public Color SpeakerNameColor => speakerNameColor;
        public int NextEntryIndex => nextEntryIndex;
        public IReadOnlyList<DialogueChoice> Choices => choices;
        public string CompletionEventId => completionEventId;
    }

    [Serializable]
    public sealed class DialogueChoice
    {
        [SerializeField] private string text;
        [Tooltip("Entry index to display after this choice. -1 ends the dialogue.")]
        [SerializeField] private int nextEntryIndex = -1;
        [Tooltip("Optional ID raised when this choice is selected.")]
        [SerializeField] private string completionEventId;
        [Tooltip("All conditions must be met for this choice to appear.")]
        [SerializeField] private List<GameStateCondition> requiredConditions = new();
        [Tooltip("Optional threshold across a specific set of evidence clues.")]
        [SerializeField] private GameStateEvidenceRequirement evidenceRequirement = new();

        public string Text => text;
        public int NextEntryIndex => nextEntryIndex;
        public string CompletionEventId => completionEventId;

        public bool IsAvailable(GameState gameState)
        {
            foreach (GameStateCondition condition in requiredConditions)
            {
                if (!condition.IsMet(gameState)) return false;
            }
            return evidenceRequirement == null || evidenceRequirement.IsMet(gameState);
        }
    }
}

