using System;
using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Boîte de dialogue en bas de l'écran (le texte s'écrit lettre par lettre).
    /// Bloque le PlayerController pendant la discussion.
    /// La progression des lignes utilise DialogueSequence (code de l'équipe).
    /// Utilisation : DialogueBox.Show("Ermite", new[] { "Bonjour", "Bonne route !" }, () => { ... });
    /// </summary>
    public class DialogueBox : MonoBehaviour
    {
        // Position et taille de la boîte (résolution virtuelle 640x360 de PixelGUI)
        private const float MaxWidth = 560f;
        private const float ScreenMargin = 20f;
        private const float Top = 264f;
        private const float Height = 88f;
        private const float Padding = 12f;
        private const float BlinkPeriod = 0.8f;
        private const float BlinkVisibleTime = 0.5f;
        private const string ContinueArrow = "▼";

        private static DialogueBox _instance;

        public static bool IsOpen => _instance != null && _instance.HasActiveLine;

        /// <summary>Frame où la boîte s'est fermée : évite de rouvrir le dialogue avec la même touche.</summary>
        public static int LastClosedFrame { get; private set; } = -1;

        [SerializeField] private float charsPerSecond = 45f;

        private string _speaker;
        private DialogueSequence _sequence;
        private float _visibleChars;
        private int _openedFrame;
        private Action _onDone;
        private PlayerController _player;

        private bool HasActiveLine => _sequence != null && _sequence.IsActive;

        private string CurrentLine => _sequence.CurrentLine;

        private bool IsLineFullyShown => _visibleChars >= CurrentLine.Length;

        /// <summary>Ouvre la boîte avec les lignes données. onDone est appelé à la fin.</summary>
        public static void Show(string speaker, string[] lines, Action onDone = null)
        {
            if (lines == null || lines.Length == 0)
            {
                onDone?.Invoke();
                return;
            }
            GetOrCreateInstance().Open(speaker, lines, onDone);
        }

        private static DialogueBox GetOrCreateInstance()
        {
            if (_instance == null)
                _instance = new GameObject("DialogueBox").AddComponent<DialogueBox>();
            return _instance;
        }

        private void Open(string speaker, string[] lines, Action onDone)
        {
            _speaker = speaker;
            _sequence = new DialogueSequence(lines);
            _sequence.Begin();
            _visibleChars = 0f;
            _onDone = onDone;
            _openedFrame = Time.frameCount;
            SetPlayerCanMove(false);
        }

        private void Update()
        {
            if (!HasActiveLine || Time.frameCount == _openedFrame) return;

            RevealLetters();
            if (GameInput.Confirm)
                OnConfirmPressed();
        }

        private void RevealLetters()
        {
            _visibleChars = Mathf.Min(CurrentLine.Length, _visibleChars + charsPerSecond * Time.deltaTime);
        }

        // 1er appui : afficher toute la ligne. 2e appui : ligne suivante.
        private void OnConfirmPressed()
        {
            if (!IsLineFullyShown)
            {
                _visibleChars = CurrentLine.Length;
                return;
            }

            _visibleChars = 0f;
            if (!_sequence.Next())
                Close();
        }

        private void Close()
        {
            _sequence = null;
            LastClosedFrame = Time.frameCount;
            SetPlayerCanMove(true);

            // onDone peut ouvrir un autre dialogue : on le vide avant de l'appeler
            Action done = _onDone;
            _onDone = null;
            done?.Invoke();
        }

        private void SetPlayerCanMove(bool canMove)
        {
            if (_player == null)
                _player = FindFirstObjectByType<PlayerController>();
            if (_player != null)
                _player.enabled = canMove;
        }

        private void OnGUI()
        {
            if (!HasActiveLine) return;

            Rect box = BoxRect();
            PixelGUI.Window(box);
            DrawSpeaker(box);
            DrawLine(box);
            DrawContinueArrow(box);
        }

        private static Rect BoxRect()
        {
            float width = Mathf.Min(MaxWidth, PixelGUI.VirtualWidth - ScreenMargin);
            float x = (PixelGUI.VirtualWidth - width) / 2f;
            return new Rect(x, Top, width, Height);
        }

        private void DrawSpeaker(Rect box)
        {
            if (string.IsNullOrEmpty(_speaker)) return;
            PixelGUI.Text(new Rect(box.x + Padding, box.y + 6f, box.width - 2f * Padding, 18f),
                          _speaker, 12, PixelGUI.Highlight);
        }

        private void DrawLine(Rect box)
        {
            int letters = Mathf.Clamp(Mathf.FloorToInt(_visibleChars), 0, CurrentLine.Length);
            PixelGUI.Text(new Rect(box.x + Padding, box.y + 24f, box.width - 2f * Padding, 56f),
                          CurrentLine.Substring(0, letters), 13);
        }

        // Petite flèche qui clignote quand la ligne est entièrement affichée
        private void DrawContinueArrow(Rect box)
        {
            bool blinkOn = Mathf.Repeat(Time.time, BlinkPeriod) < BlinkVisibleTime;
            if (IsLineFullyShown && blinkOn)
                PixelGUI.Text(new Rect(box.x + box.width - 26f, box.y + 66f, 16f, 16f),
                              ContinueArrow, 11, PixelGUI.TextColor);
        }
    }
}
