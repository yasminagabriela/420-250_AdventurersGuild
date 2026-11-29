using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public GameObject victoryText;
    public GameObject restartButton;
    public GameObject nextButton;

    public void Victory()
    {
        LevelProgress.CompleteCurrentLevel();   // débloque le niveau suivant dans le menu
        Time.timeScale = 0f;                    // le jeu s'arrête derrière l'écran de victoire
        victoryPanel.SetActive(true);
        victoryText.SetActive(true);
        restartButton.SetActive(true);
        nextButton.SetActive(true);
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