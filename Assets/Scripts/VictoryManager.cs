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
        LevelProgress.CompleteCurrentLevel();  // débloque le niveau suivant dans le menu
        victoryPanel.SetActive(true);
        victoryText.SetActive(true);
        restartButton.SetActive(true);
        nextButton.SetActive(true);
    }

    public void RestartGame()
    {
        IntroManager.introOver = false;
        BattleContext.DefeatedEnemies.Clear();     // les ennemis reviennent
        BattleContext.HasReturnPosition = false;   // le joueur repart du début
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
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