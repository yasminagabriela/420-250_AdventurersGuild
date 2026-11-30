using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public GameObject victoryText;
    public GameObject restartButton;
    public GameObject nextButton;
    public GameObject[] hideOnVictory;   // UI à cacher pendant l'écran de victoire

    [Header("Musique de victoire (optionnel)")]
    [Tooltip("Vide = pas de musique, la musique du niveau continue.")]
    [SerializeField] private AudioClip victoryMusic;
    [Range(0f, 1f)][SerializeField] private float volume = 0.8f;
    [Tooltip("Coché = la musique recommence en boucle.")]
    [SerializeField] private bool loop = false;

    public void Victory()
    {
        LevelProgress.CompleteCurrentLevel();   // débloque le niveau suivant dans le menu
        Time.timeScale = 0f;                    // le jeu s'arrête derrière l'écran de victoire
                                                // Cacher la barre de vie (et autre UI du jeu) derrière l'écran de victoire
        foreach (GameObject ui in hideOnVictory)
        {
            if (ui != null)
                ui.SetActive(false);
        }
        victoryPanel.SetActive(true);
        victoryText.SetActive(true);
        restartButton.SetActive(true);
        nextButton.SetActive(true);
        PlayVictoryMusic();
    }

    private void PlayVictoryMusic()
    {
        if (victoryMusic == null) return;

        // Arrête la musique du niveau (et les autres sons) pour laisser place à la victoire
        foreach (AudioSource s in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            s.Stop();

        AudioListener.pause = false;
        AudioSource source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.clip = victoryMusic;
        source.volume = volume;
        source.loop = loop;
        source.playOnAwake = false;
        source.Play();
    }

    public void RestartGame()
    {
        // Nouvelle partie : efface tout ce qui vient de la partie précédente
        Time.timeScale = 1f;
        IntroManager.introOver = false;
        NPCInteraction.ResetProgress();
        BattleContext.HasReturnPosition = false;   // le joueur repart du début
        BattleContext.DefeatedEnemies.Clear();     // les ennemis reviennent
        BattleContext.IgnoreBattlesUntil = 0f;
        Inventory.Vider();                         // les clés reviennent sur la carte

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        Inventory.Vider();

        int next = SceneManager.GetActiveScene().buildIndex + 1;
        string path = next < SceneManager.sceneCountInBuildSettings
            ? SceneUtility.GetScenePathByBuildIndex(next)
            : "";

        // Seulement si la scène suivante est un niveau, sinon retour au menu
        if (path.Contains("Level_"))
            SceneManager.LoadScene(next);
        else
            SceneManager.LoadScene("MainMenu");
    }
}