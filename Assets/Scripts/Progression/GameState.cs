using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class GameState : MonoBehaviour
    {
        private readonly HashSet<string> discoveredClues = new();
        private readonly HashSet<string> acquiredItems = new();
        private readonly HashSet<string> completedPuzzles = new();
        private readonly HashSet<string> unlockedSecrets = new();
        private readonly Dictionary<string, bool> narrativeFlags = new();

        public event Action StateChanged;
        public event Action StateReset;

        public int DiscoveredClueCount => discoveredClues.Count;
        public int AcquiredItemCount => acquiredItems.Count;
        public int CompletedPuzzleCount => completedPuzzles.Count;
        public int UnlockedSecretCount => unlockedSecrets.Count;

        public bool AddClue(string clueId) => AddUnique(discoveredClues, clueId);
        public bool AddItem(string itemId) => AddUnique(acquiredItems, itemId);
        public bool CompletePuzzle(string puzzleId) => AddUnique(completedPuzzles, puzzleId);
        public bool UnlockSecret(string secretId) => AddUnique(unlockedSecrets, secretId);

        public bool HasClue(string clueId) => Contains(discoveredClues, clueId);
        public bool HasItem(string itemId) => Contains(acquiredItems, itemId);
        public bool IsPuzzleComplete(string puzzleId) => Contains(completedPuzzles, puzzleId);
        public bool IsSecretUnlocked(string secretId) => Contains(unlockedSecrets, secretId);

        public bool GetNarrativeFlag(string flagId)
        {
            return IsValidId(flagId) && narrativeFlags.TryGetValue(flagId, out bool value) && value;
        }

        public bool SetNarrativeFlag(string flagId, bool value)
        {
            if (!IsValidId(flagId))
            {
                return false;
            }

            if (narrativeFlags.TryGetValue(flagId, out bool currentValue) && currentValue == value)
            {
                return false;
            }

            narrativeFlags[flagId] = value;
            StateChanged?.Invoke();
            return true;
        }

        public void ResetAllState()
        {
            discoveredClues.Clear();
            acquiredItems.Clear();
            completedPuzzles.Clear();
            unlockedSecrets.Clear();
            narrativeFlags.Clear();
            StateChanged?.Invoke();
            StateReset?.Invoke();
        }

        private bool AddUnique(HashSet<string> collection, string id)
        {
            if (!IsValidId(id) || !collection.Add(id))
            {
                return false;
            }

            StateChanged?.Invoke();
            return true;
        }

        private static bool Contains(HashSet<string> collection, string id)
        {
            return IsValidId(id) && collection.Contains(id);
        }

        private static bool IsValidId(string id)
        {
            return !string.IsNullOrWhiteSpace(id);
        }
    }
}

