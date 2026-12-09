using GrandNocturne.Dialogue;
using UnityEngine;

namespace GrandNocturne.Interaction
{
    [RequireComponent(typeof(Interactable))]
    public sealed class StaticExamination : MonoBehaviour
    {
        [SerializeField] private ExaminationPanelUI examinationPanel;
        [SerializeField] private Sprite examinationImage;
        [SerializeField, TextArea(2, 5)] private string caption;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence followUpDialogue;
        [SerializeField] private ConditionalExaminationDialogue conditionalDialogue;

        private Interactable interactable;

        private void Awake()
        {
            interactable = GetComponent<Interactable>();
        }

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(Examine);
        }

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(Examine);
        }

        public void Examine()
        {
            examinationPanel?.Show(
                interactable.DisplayName,
                examinationImage,
                caption,
                StartFollowUpDialogue);
        }

        private void StartFollowUpDialogue()
        {
            DialogueSequence selectedDialogue = conditionalDialogue != null
                ? conditionalDialogue.ResolveDialogue()
                : followUpDialogue;
            if (selectedDialogue != null)
            {
                dialogueManager?.StartDialogue(selectedDialogue);
            }
        }
    }
}
