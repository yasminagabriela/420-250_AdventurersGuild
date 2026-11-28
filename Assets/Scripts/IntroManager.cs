using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class IntroManager : MonoBehaviour
{
    public GameObject introPanel;

    [Header("Intro en plusieurs paragraphes")]
    public TMP_Text introText;
    [TextArea(2, 6)] public string[] paragraphs;

    private bool started;
    private int index;

    // Remains true throughout scene leads - ex: when battle ends 
    public static bool introOver;

    // Resets when pressed Play again in the editor 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetIntro()
    {
        introOver = false;
    }

    void Start()
    {
        if (introOver)
        {
            // skip intro
            started = true;
            introPanel.SetActive(false);
            Time.timeScale = 1f;
            return;
        }
        introPanel.SetActive(true);
        // game freeze 
        Time.timeScale = 0f;

        if (paragraphs == null || paragraphs.Length == 0 || introText == null) return;
        introText.text = paragraphs[index];
    }

    void Update()
    {
        if (started) 
            return;

        bool enterPressed = Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;

        if (!enterPressed) return;

        if (paragraphs == null || paragraphs.Length == 0)
        {
            StartGame();
            return;
        }

        index++;
        if (index >= paragraphs.Length)
        {
            StartGame();
        }
        else
        {
            if (paragraphs == null || paragraphs.Length == 0 || introText == null) return;
            introText.text = paragraphs[index];
        }
    }

    void StartGame()
    {
        started = true;
        introOver = true;
        introPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}