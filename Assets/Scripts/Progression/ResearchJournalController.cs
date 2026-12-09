using System.Text;
using GrandNocturne.Dialogue;
using GrandNocturne.Gameplay;
using GrandNocturne.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandNocturne.Progression
{
    public sealed class ResearchJournalController : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private CanvasGroup journalGroup;
        [SerializeField] private TMP_Text observationsText;
        [SerializeField] private TMP_Text performerRecordsText;
        [SerializeField] private TMP_Text acquiredObjectsText;
        [SerializeField] private TopDownPlayerController playerMovement;
        [SerializeField] private PlayerInteraction playerInteraction;

        private InputAction toggleAction;
        private bool movementWasEnabled, interactionWasEnabled;
        public bool IsOpen { get; private set; }

        private void Awake(){toggleAction=new InputAction("Toggle Journal",InputActionType.Button,"<Keyboard>/j");SetVisible(false);}
        private void OnEnable(){toggleAction.performed+=Toggle;toggleAction.Enable();if(gameState!=null)gameState.StateChanged+=Refresh;}
        private void OnDisable(){toggleAction.performed-=Toggle;toggleAction.Disable();if(gameState!=null)gameState.StateChanged-=Refresh;if(IsOpen)Close();}
        private void OnDestroy()=>toggleAction?.Dispose();
        private void Toggle(InputAction.CallbackContext _){if(IsOpen)Close();else Open();}
        public void Open(){if(IsOpen||Time.timeScale<=0f||(dialogueManager!=null&&dialogueManager.IsDialogueActive))return;movementWasEnabled=playerMovement!=null&&playerMovement.enabled;interactionWasEnabled=playerInteraction!=null&&playerInteraction.InteractionEnabled;if(playerMovement!=null)playerMovement.enabled=false;if(playerInteraction!=null)playerInteraction.SetInteractionEnabled(false);Refresh();IsOpen=true;SetVisible(true);}
        public void Close(){if(!IsOpen)return;IsOpen=false;SetVisible(false);if(playerMovement!=null)playerMovement.enabled=movementWasEnabled;if(playerInteraction!=null)playerInteraction.SetInteractionEnabled(interactionWasEnabled);}
        public void Refresh(){if(gameState==null)return;observationsText.text=BuildObservations();performerRecordsText.text=BuildRecords();acquiredObjectsText.text=gameState.HasItem("item.brass_key")?"• Brass Key — A small key drawn from Mirror II's reflection.":"No objects acquired.";}
        private string BuildObservations(){StringBuilder b=new();Add(b,"clue.room1_empty_table","The physical table was completely empty.");Add(b,"clue.room1_mirror_key","A brass key appeared in a reflection despite being absent from the physical room.");Add(b,"clue.room2_floorboards","The floorboards continue beneath the apparently solid wall.");Add(b,"clue.room2_curtain","A draft suggests that the wall conceals an opening.");Add(b,"clue.room2_hollow_wall","The chamber's wall sounds hollow.");Add(b,"clue.room2_painting","Historical illustrations depict an archway in the same location.");Add(b,"clue.room3_performer","One mirror presents Vesper as a deliberate performer.");Add(b,"clue.room3_monster","One mirror resembles the creature in historical accounts.");Add(b,"clue.room3_unknown","One mirror refuses to give Vesper a recognizable face.");return b.Length==0?"No observations recorded.":b.ToString().TrimEnd();}
        private string BuildRecords(){StringBuilder b=new();if(gameState.HasClue("VesperIdentityClue"))b.AppendLine("• Vesper — Their appearance seems to be influenced by the perceptions of those who observe them.");if(gameState.IsSecretUnlocked("TheFourthMirror"))b.AppendLine("• The Fourth Mirror — A hidden memory reflected nothing, not even Vesper.");foreach(string n in new[]{"Performer","Monster","Unknown","Recognition"})if(gameState.GetNarrativeFlag("FinalInterpretation."+n))b.AppendLine("• Final Interpretation — "+n+".");return b.Length==0?"No performer records discovered.":b.ToString().TrimEnd();}
        private void Add(StringBuilder b,string id,string text){if(gameState.HasClue(id))b.AppendLine("• "+text);}
        private void SetVisible(bool v){if(journalGroup==null)return;journalGroup.alpha=v?1:0;journalGroup.interactable=v;journalGroup.blocksRaycasts=v;}
    }
}
