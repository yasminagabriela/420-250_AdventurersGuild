using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Suit la progression du niveau 4 :
    /// 1. parler à l'ermite, 2. tuer tous les ennemis, 3. battre le boss, 4. parler à la fée.
    /// Lu par le HUD (texte de l'objectif) et par le BossGate (boss bloqué ou non).
    /// </summary>
    public class ObjectiveTracker : MonoBehaviour
    {
        [Tooltip("L'ermite à qui il faut parler en premier.")]
        [SerializeField] private NpcDialogue hermit;

        [Tooltip("enemyId des BattleTrigger à vaincre avant le boss.")]
        [SerializeField]
        private string[] enemyIds =
        {
            "serpent_1", "serpent_2", "champignon_1", "champignon_2", "feufollet_1"
        };

        [Tooltip("enemyId du BattleTrigger du boss final.")]
        [SerializeField] private string bossEnemyId = "sirene_boss";

        public int TotalEnemies => enemyIds.Length;

        public int DefeatedEnemies => LevelObjectives.CountDefeated(enemyIds, BattleContext.DefeatedEnemies);

        public int RemainingEnemies => TotalEnemies - DefeatedEnemies;

        public bool IsBossUnlocked => LevelObjectives.IsBossUnlocked(DefeatedEnemies, TotalEnemies);

        public ObjectiveStep CurrentStep => LevelObjectives.GetStep(
            HermitTalkedTo, DefeatedEnemies, TotalEnemies, BossDefeated);

        private bool HermitTalkedTo => hermit == null || hermit.HasBeenTalkedTo;

        private bool BossDefeated => BattleContext.DefeatedEnemies.Contains(bossEnemyId);
    }
}
