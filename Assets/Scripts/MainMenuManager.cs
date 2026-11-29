using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Menu principal (scène "MainMenu").
/// - Seuls les niveaux débloqués sont cliquables, les autres sont gris.
/// - Le niveau à jouer (le plus haut débloqué) clignote avec un contour.
/// Boutons : Start -> Play(), Quitter -> Quit(), Level N -> LoadLevel(N) (fait tout seul).
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [System.Serializable]
    public class LevelSlot
    {
        [Tooltip("Numéro du niveau (1 = Level_01).")]
        public int level = 1;
        public Button button;
        [Tooltip("Image du personnage au-dessus du bouton (optionnel).")]
        public Graphic character;
    }

    [Header("Niveaux")]
    [SerializeField] private LevelSlot[] levels;

    [Header("Look")]
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    [SerializeField] private Color blinkColor = new Color(1f, 0.85f, 0.1f, 1f);
    [SerializeField] private float blinkSpeed = 3f;
    [SerializeField] private Vector2 blinkThickness = new Vector2(8f, -8f);

    [Header("Musique du menu (optionnel)")]
    [SerializeField] private AudioClip menuMusic;
    [Range(0f, 1f)][SerializeField] private float volume = 0.6f;

    private Outline _blink;
    private readonly Dictionary<Graphic, Color> _originalColors = new Dictionary<Graphic, Color>();

    private void Start()
    {
        // On peut arriver ici depuis la pause : tout remettre en marche
        Time.timeScale = 1f;
        AudioListener.pause = false;

        RefreshLevels();
        PlayMusic();
    }

    private void Update()
    {
        if (_blink == null) return;
        Color c = blinkColor;
        c.a = Mathf.Abs(Mathf.Sin(Time.unscaledTime * blinkSpeed));   // 0 -> 1 -> 0 ...
        _blink.effectColor = c;
    }

    /// <summary>Met chaque bouton à jour : gris et bloqué, ou ouvert (et clignotant si c'est le niveau à jouer).</summary>
    public void RefreshLevels()
    {
        StopBlinking();
        if (levels == null) return;

        int current = CurrentLevel();
        foreach (LevelSlot slot in levels)
        {
            if (slot == null || slot.button == null) continue;

            bool open = LevelProgress.IsUnlocked(slot.level);
            ConnectButton(slot, open);
            ShowLockedState(slot, open);
            if (slot.level == current)
                StartBlinking(slot.button);
        }
    }

    private void ConnectButton(LevelSlot slot, bool open)
    {
        int level = slot.level;
        slot.button.onClick.RemoveAllListeners();
        slot.button.onClick.AddListener(() => LoadLevel(level));
        slot.button.interactable = open;
    }

    // Gris sur le bouton, son texte et le personnage quand c'est bloqué
    private void ShowLockedState(LevelSlot slot, bool open)
    {
        foreach (Graphic graphic in slot.button.GetComponentsInChildren<Graphic>(true))
        {
            if (graphic != slot.button.targetGraphic)
                SetLocked(graphic, !open);
        }

        ColorBlock colors = slot.button.colors;
        colors.disabledColor = lockedColor;
        slot.button.colors = colors;

        if (slot.character != null)
            SetLocked(slot.character, !open);
    }

    private void StartBlinking(Button button)
    {
        _blink = button.gameObject.AddComponent<Outline>();
        _blink.effectDistance = blinkThickness;
    }

    private void StopBlinking()
    {
        if (_blink != null)
            Destroy(_blink);
        _blink = null;
    }

    // Gris si bloqué, sinon on remet la couleur d'origine (choisie dans l'Inspector)
    private void SetLocked(Graphic g, bool locked)
    {
        if (!_originalColors.ContainsKey(g)) _originalColors[g] = g.color;
        g.color = locked ? lockedColor : _originalColors[g];
    }

    // Le niveau à jouer = le plus haut débloqué qui existe dans le menu
    private int CurrentLevel()
    {
        int best = 1;
        foreach (LevelSlot slot in levels)
            if (slot != null && LevelProgress.IsUnlocked(slot.level) && slot.level > best) best = slot.level;
        return best;
    }

    /// <summary>Bouton Start : lance le niveau à jouer (celui qui clignote).</summary>
    public void Play()
    {
        LoadLevel(levels != null && levels.Length > 0 ? CurrentLevel() : 1);
    }

    public void LoadLevel(int level)
    {
        if (!LevelProgress.IsUnlocked(level)) return;   // sécurité

        GameFlow.ResetLevelState();   // nouvelle partie : ennemis revenus, joueur au départ
        SceneManager.LoadScene(LevelProgress.SceneName(level));
    }

    /// <summary>Pour tester (clic droit sur le composant > Réinitialiser la progression).</summary>
    [ContextMenu("Réinitialiser la progression")]
    public void ResetProgress()
    {
        LevelProgress.ResetProgress();
        if (Application.isPlaying) RefreshLevels();
        Debug.Log("[LevelProgress] Progression remise à zéro : seul le niveau 1 est ouvert");
    }

    public void Quit()
    {
        GameFlow.Quit();
    }

    private void PlayMusic()
    {
        SoundPlayer.Play(gameObject, menuMusic, volume, true);
    }
}
