using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class NPCInteraction : MonoBehaviour
{
    private const string PlayerTag = "Player";
    private static readonly int IsTalkingParam = Animator.StringToHash("IsTalking");

    [SerializeField] private Animator animator;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, TextArea(2, 5)] private string[] lines;
    [SerializeField] private UnityEvent onDialogueFinished;

    private bool playerNearby = false;
    private DialogueSequence dialogue;

    private void Start()
    {
        dialoguePanel.SetActive(false);
        dialogue = new DialogueSequence(lines);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(PlayerTag))
            playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(PlayerTag))
        {
            playerNearby = false;
            if (dialogue.IsActive)
                StopTalking();
        }
    }

    private void Update()
    {
        if (!playerNearby || !Keyboard.current.eKey.wasPressedThisFrame) return;

        if (!dialogue.IsActive)
            StartTalking();
        else
            NextLine();
    }

    private void StartTalking()
    {
        if (!dialogue.Begin())
            return;

        animator.SetBool(IsTalkingParam, true);
        dialoguePanel.SetActive(true);
        dialogueText.text = dialogue.CurrentLine;
    }

    private void NextLine()
    {
        if (dialogue.Next())
        {
            dialogueText.text = dialogue.CurrentLine;
            return;
        }

        // Toutes les lignes ont été lues (différent de s'éloigner du NPC)
        bool finished = dialogue.IsFinished;
        StopTalking();

        if (finished)
            onDialogueFinished?.Invoke();
    }

    private void StopTalking()
    {
        dialogue.Cancel();

        if (animator != null)
            animator.SetBool(IsTalkingParam, false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}