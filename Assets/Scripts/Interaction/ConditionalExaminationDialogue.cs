using GrandNocturne.Dialogue;
using GrandNocturne.Progression;
using UnityEngine;

namespace GrandNocturne.Interaction
{
    public sealed class ConditionalExaminationDialogue : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private MirrorAlignmentZone alignmentZone;
        [SerializeField] private DialogueSequence defaultDialogue;
        [SerializeField] private DialogueSequence alignedDialogue;
        [SerializeField] private DialogueSequence insufficientEvidenceDialogue;
        [SerializeField] private GameStateEvidenceRequirement evidenceRequirement = new();

        public DialogueSequence ResolveDialogue()
        {
            if (alignmentZone == null || !alignmentZone.IsAligned) return defaultDialogue;
            if (!evidenceRequirement.IsMet(gameState) && insufficientEvidenceDialogue != null)
                return insufficientEvidenceDialogue;
            return alignedDialogue != null ? alignedDialogue : defaultDialogue;
        }
    }
}
