# Puzzle and Progression Framework

Milestone 4 uses short, stable string identifiers to connect observations, items,
puzzles, narrative decisions, and secrets without coupling scene presentation to
puzzle logic. State is session-only and is owned by the scene's `GameState`.

## Building a puzzle

1. Choose unique, descriptive identifiers such as `clue.empty_table`,
   `item.brass_key`, and `puzzle.locked_door`.
2. Add an `Interactable` to the object that the player can inspect or use.
3. Add `GameStateAction` when an interaction should record a clue, item, completed
   puzzle, narrative flag, or secret. Optional feedback is shown only when state
   actually changes, so repeated interactions do not inflate progress.
4. Add `GameStateCondition` entries to a `StateConditionWatcher`,
   `CollectibleItem`, or `ConditionalDoor` to require particular state values.
5. Keep sprites, animations, and collision objects in separate referenced child
   GameObjects. Components change those references without making artwork part of
   the puzzle state.
6. Add conditions to a `DialogueChoice` when evidence should control whether that
   choice is offered. Dialogue content remains in `DialogueSequence` assets.

When a choice should require a threshold rather than every clue, configure its
`Evidence Requirement` with the eligible clue identifiers and `Minimum Matches`.
Only distinct clues recorded by `GameState` count, so repeated inspections cannot
inflate the threshold. Room II uses four eligible observations with a minimum of two.

## Reusable components

- `GameState`: records unique state and exposes add/check/update/reset methods.
- `GameStateAction`: records one state change from an existing interaction.
- `StateConditionWatcher`: reveals or hides objects and toggles colliders whenever
  its conditions change.
- `CollectibleItem`: checks conditions, records one unique item, and hides the
  collected scene object.
- `ConditionalDoor`: selects locked or unlocked dialogue, records completion, and
  independently changes the door visual and collision barrier.
- `ProgressFeedbackUI`: displays short observation, collection, and completion
  messages through the shared uGUI/TMP canvas.
- `RoomEntranceDialogueTrigger`: starts a configured sequence once when the player
  first crosses a room trigger and resets with the current session state.
- `FinalEncounterController`: owns a single narrative decision, records one
  `FinalInterpretation.*` flag, completes Puzzle III, and prevents reselection.
- `FinalExit`: remains unavailable until the final decision, then plays the exit
  sequence, removes its collision barrier, and displays level-complete feedback.
- `SecretPassageController`: enables a concealed passage only when its required
  clue and narrative interpretation are both present. It also waits for active
  dialogue to finish before exposing the interaction prompt.
- `SecretDiscovery`: starts a one-time optional sequence and records its stable
  secret identifier through `GameState.UnlockSecret` when the sequence completes.

## The Fourth Mirror unlock

The concealed Room III curtain requires both `VesperIdentityClue` and
`FinalInterpretation.Recognition`. Recognition still unlocks the ordinary main
exit; the secret route is an optional side path. Completing its dialogue records
`TheFourthMirror`, which remains queryable through
`GameState.IsSecretUnlocked("TheFourthMirror")` until the gameplay session ends.

Additional secrets can reuse the same pattern: choose a stable secret ID, place
the prerequisite clues or flags in `GameState`, configure a conditional passage,
and let a `SecretDiscovery` event call `UnlockSecret`. Persistent saving is kept
outside this framework until a later milestone requires it.

## Journal and hints

`ResearchJournalController` derives all visible entries from `GameState`; content
is never stored separately, so undiscovered clues, records, and secrets remain
hidden. `ContextualHintSystem` selects short Vesper dialogue assets from existing
puzzle IDs and refuses requests while dialogue, the journal, or a pause is active.

## Resetting

Call `GameState.ResetAllState()` when beginning a new game. State-aware scene
components subscribe to the reset event and restore their serialized initial
presentation. Reloading `LaughingHouse` also creates a new, empty session state.

This framework intentionally does not provide persistent saves, item quantities,
quest graphs, or a generalized rules editor. Add those only when a later milestone
requires them.
