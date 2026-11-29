using UnityEngine;

/// <summary>
/// Ce qui est commun aux écrans de fin et au menu (Victoire, Game Over, Menu principal) :
/// noms des scènes, remise à zéro d'un niveau et sortie du jeu.
/// </summary>
public static class GameFlow
{
    public const string MainMenuScene = "MainMenu";
    public const string FirstLevelScene = "Level_01";
    public const string LevelScenePrefix = "Level_";

    /// <summary>
    /// Nouvelle tentative d'un niveau : le jeu repart, les ennemis reviennent
    /// et le joueur recommence au point de départ.
    /// </summary>
    public static void ResetLevelState()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        BattleContext.DefeatedEnemies.Clear();
        BattleContext.HasReturnPosition = false;
        BattleContext.IgnoreBattlesUntil = 0f;
    }

    /// <summary>Vrai si le chemin ou le nom de scène correspond à un niveau (ex. Level_03).</summary>
    public static bool IsLevelScene(string sceneNameOrPath)
    {
        return !string.IsNullOrEmpty(sceneNameOrPath) && sceneNameOrPath.Contains(LevelScenePrefix);
    }

    /// <summary>Quitte le jeu (ou arrête le Play dans Unity).</summary>
    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
