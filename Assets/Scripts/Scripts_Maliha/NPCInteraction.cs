using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NPCInteraction : MonoBehaviour
{
    private const string PlayerTag = "Player";
    // .StringToHash converts name to number once. Faster for unity than passing a string
    private static readonly int IsTalkingParam = Animator.StringToHash("IsTalking");
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, TextArea(2, 5)] private string[] lines;

    private bool playerNearby = false;
    private bool isTalking = false;
    private int lineIndex = 0;

    private void Start()
    {
        dialoguePanel.SetActive(false);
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
            if (isTalking)
                StopTalking();
        }
    }


    private void Update()
    {
        if (!playerNearby || !Keyboard.current.eKey.wasPressedThisFrame) return;

        if (!isTalking)
            StartTalking();
        else
            NextLine();
    }

    private void StartTalking()
    {
        if (lines.Length == 0) 
            return;
        isTalking = true;
        lineIndex = 0;
        animator.SetBool(IsTalkingParam, true);
        dialoguePanel.SetActive(true);
        dialogueText.text = lines[lineIndex];
    }

    private void NextLine()
    {
        lineIndex++;
        if (lineIndex < lines.Length)
            dialogueText.text = lines[lineIndex];
        else
            StopTalking();
    }

    private void StopTalking()
    {
        isTalking = false;

        if (animator != null)
            animator.SetBool(IsTalkingParam, false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}