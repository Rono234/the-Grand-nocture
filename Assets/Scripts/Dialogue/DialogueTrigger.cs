using UnityEngine;
using GrandNocturne.Interaction;

namespace GrandNocturne.Dialogue
{
    [RequireComponent(typeof(Interactable))]
    public sealed class DialogueTrigger : MonoBehaviour
    {
        [SerializeField] private DialogueSequence dialogueSequence;
        [SerializeField] private DialogueManager dialogueManager;

        public DialogueSequence DialogueSequence => dialogueSequence;

        private Interactable interactable;

        private void Awake()
        {
            interactable = GetComponent<Interactable>();
        }

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(StartDialogue);
        }

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(StartDialogue);
        }

        public void StartDialogue()
        {
            dialogueManager?.StartDialogue(dialogueSequence);
        }
    }
}

