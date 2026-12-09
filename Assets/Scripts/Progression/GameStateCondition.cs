using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public enum GameStateValueType
    {
        Clue,
        Item,
        CompletedPuzzle,
        NarrativeFlag,
        Secret
    }

    [Serializable]
    public sealed class GameStateCondition
    {
        [SerializeField] private GameStateValueType valueType;
        [SerializeField] private string identifier;
        [SerializeField] private bool expectedValue = true;

        public GameStateValueType ValueType => valueType;
        public string Identifier => identifier;
        public bool ExpectedValue => expectedValue;

        public bool IsMet(GameState gameState)
        {
            if (gameState == null)
            {
                return false;
            }

            bool actualValue = valueType switch
            {
                GameStateValueType.Clue => gameState.HasClue(identifier),
                GameStateValueType.Item => gameState.HasItem(identifier),
                GameStateValueType.CompletedPuzzle => gameState.IsPuzzleComplete(identifier),
                GameStateValueType.NarrativeFlag => gameState.GetNarrativeFlag(identifier),
                GameStateValueType.Secret => gameState.IsSecretUnlocked(identifier),
                _ => false
            };

            return actualValue == expectedValue;
        }
    }

    [Serializable]
    public sealed class GameStateEvidenceRequirement
    {
        [SerializeField] private List<string> clueIdentifiers = new();
        [SerializeField, Min(0)] private int minimumMatches;

        public IReadOnlyList<string> ClueIdentifiers => clueIdentifiers;
        public int MinimumMatches => minimumMatches;

        public bool IsMet(GameState gameState)
        {
            if (minimumMatches <= 0) return true;
            if (gameState == null || clueIdentifiers.Count < minimumMatches) return false;

            int matches = 0;
            foreach (string clueId in clueIdentifiers)
            {
                if (!gameState.HasClue(clueId)) continue;
                matches++;
                if (matches >= minimumMatches) return true;
            }

            return false;
        }
    }
}

