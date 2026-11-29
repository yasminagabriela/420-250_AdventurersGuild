using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AdventurersGuild
{
    /// <summary>
    /// Mémoire de ce qui s'est passé dans le niveau (PNJ déjà rencontré, coffre ouvert, cadeau reçu).
    /// Variable static : elle survit au passage par la BattleScene.
    /// Elle est vidée quand le niveau recommence à zéro (menu, Rejouer, Game Over).
    /// </summary>
    public static class StoryFlags
    {
        private static readonly HashSet<string> Flags = new HashSet<string>();

        public static bool Has(string flag) => Flags.Contains(flag);

        public static void Set(string flag) => Flags.Add(flag);

        public static void Clear() => Flags.Clear();

        /// <summary>Nom unique d'un drapeau pour un objet de la scène active, ex. "reward:Level_04:Ermite".</summary>
        public static string For(string kind, string objectName) =>
            $"{kind}:{SceneManager.GetActiveScene().name}:{objectName}";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            Clear();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // Retour de combat = on garde la mémoire. Sinon le niveau recommence : on oublie tout.
        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!BattleContext.HasReturnPosition)
                Clear();
        }
    }
}
