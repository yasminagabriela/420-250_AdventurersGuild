using System.Collections.Generic;

namespace AdventurersGuild
{
    /// <summary>Les étapes du niveau 4, dans l'ordre.</summary>
    public enum ObjectiveStep
    {
        TalkToHermit,    // 1. Parler à l'ermite
        DefeatEnemies,   // 2. Tuer tous les ennemis avant le boss
        DefeatBoss,      // 3. Battre le boss final (la sirène)
        TalkToFairy      // 4. Parler à la fée
    }

    /// <summary>
    /// Règles des objectifs du niveau 4, sans MonoBehaviour : faciles à tester en EditMode.
    /// </summary>
    public static class LevelObjectives
    {
        /// <summary>Étape actuelle selon ce que le joueur a déjà fait.</summary>
        public static ObjectiveStep GetStep(bool hermitTalkedTo, int defeatedEnemies, int totalEnemies, bool bossDefeated)
        {
            if (bossDefeated)
                return ObjectiveStep.TalkToFairy;
            if (!hermitTalkedTo)
                return ObjectiveStep.TalkToHermit;
            if (!IsBossUnlocked(defeatedEnemies, totalEnemies))
                return ObjectiveStep.DefeatEnemies;
            return ObjectiveStep.DefeatBoss;
        }

        /// <summary>Le boss peut être combattu seulement quand tous les ennemis sont vaincus.</summary>
        public static bool IsBossUnlocked(int defeatedEnemies, int totalEnemies)
        {
            return defeatedEnemies >= totalEnemies;
        }

        /// <summary>Combien d'ennemis de la liste ont déjà été vaincus.</summary>
        public static int CountDefeated(IEnumerable<string> enemyIds, ICollection<string> defeatedIds)
        {
            int count = 0;
            foreach (string id in enemyIds)
            {
                if (defeatedIds.Contains(id))
                    count++;
            }
            return count;
        }
    }
}
