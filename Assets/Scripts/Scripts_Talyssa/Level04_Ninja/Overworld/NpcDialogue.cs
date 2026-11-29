using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// PNJ qui parle quand on appuie sur E à côté de lui.
    /// Peut changer de texte après une victoire (ex. la sirène), donner une récompense une seule fois
    /// et afficher l'écran de victoire de l'équipe à la fin.
    /// </summary>
    public class NpcDialogue : Interactable
    {
        // Les numéros restent les mêmes qu'avant : les valeurs déjà choisies dans l'Inspector sont gardées.
        public enum Reward
        {
            None = 0,       // aucune récompense
            HealFull = 1,   // soigne le joueur au complet
            GiveItem = 2    // met des objets dans l'inventaire (ex. 2 potions)
        }

        private const string InventoryFullMessage = "Ton inventaire est plein... Reviens me voir plus tard.";

        [SerializeField] private string speakerName = "Ermite";
        [TextArea(2, 4)][SerializeField] private string[] lines = { "Bonjour, voyageur." };

        [Header("Après une victoire (optionnel)")]
        [Tooltip("enemyId du BattleTrigger à vaincre (ex. sirene_boss). Vide = jamais.")]
        [SerializeField] private string requiredDefeatedEnemy = "";
        [TextArea(2, 4)][SerializeField] private string[] linesAfter;

        [Header("Récompense unique")]
        [SerializeField] private Reward reward = Reward.None;
        [SerializeField] private bool rewardOnlyAfterVictory;
        [SerializeField] private string rewardMessage = "";
        [Tooltip("Objet donné quand Reward = Give Item (glisser Items/Item_Potion).")]
        [SerializeField] private ItemData rewardItem;
        [Tooltip("Combien d'objets donner.")]
        [SerializeField] private int rewardItemCount = 2;

        [Header("Fin du niveau (optionnel)")]
        [Tooltip("Si rempli, affiche l'écran de victoire de l'équipe après le dialogue de victoire.")]
        [SerializeField] private VictoryManager victoryManager;

        /// <summary>Vrai quand le joueur a déjà écouté ce PNJ jusqu'au bout (objectif 1).</summary>
        public bool HasBeenTalkedTo => StoryFlags.Has(TalkedFlag);

        private string TalkedFlag => StoryFlags.For("talked", name);

        private string RewardFlag => StoryFlags.For("reward", name);

        private bool VictoryDone => !string.IsNullOrEmpty(requiredDefeatedEnemy)
                                    && BattleContext.DefeatedEnemies.Contains(requiredDefeatedEnemy);

        private bool HasVictoryLines => linesAfter != null && linesAfter.Length > 0;

        private bool CanReceiveReward => reward != Reward.None
                                         && !StoryFlags.Has(RewardFlag)
                                         && (!rewardOnlyAfterVictory || VictoryDone);

        protected override void Interact()
        {
            bool afterVictory = VictoryDone && HasVictoryLines;
            string[] toSay = afterVictory ? linesAfter : lines;
            DialogueBox.Show(speakerName, toSay, () => OnDialogueFinished(afterVictory));
        }

        private void OnDialogueFinished(bool afterVictory)
        {
            StoryFlags.Set(TalkedFlag);
            TryGiveReward();

            if (afterVictory && victoryManager != null)
                victoryManager.Victory();   // écran de victoire de l'équipe
        }

        private void TryGiveReward()
        {
            if (!CanReceiveReward) return;
            if (!GiveReward()) return;   // pas donné : il pourra réessayer plus tard

            StoryFlags.Set(RewardFlag);
            if (!string.IsNullOrEmpty(rewardMessage))
                DialogueBox.Show("", new[] { rewardMessage });
        }

        /// <summary>Donne la récompense. Retourne false si elle n'a pas pu être donnée.</summary>
        private bool GiveReward()
        {
            switch (reward)
            {
                case Reward.GiveItem:
                    return GiveItemReward();
                case Reward.HealFull:
                    HealPlayer();
                    return true;
                default:
                    return false;
            }
        }

        // Les objets vont dans la barre d'inventaire de l'équipe (les potions servent à Soigner en combat).
        private bool GiveItemReward()
        {
            if (rewardItem == null)
            {
                Debug.LogWarning($"[NpcDialogue] {name} : aucun objet dans Reward Item.");
                return false;
            }
            if (Inventory.AjouterItem(rewardItem, rewardItemCount))
                return true;

            DialogueBox.Show("", new[] { InventoryFullMessage });
            return false;
        }

        private static void HealPlayer()
        {
            HealthManager health = PlayerLocator.FindHealth();
            if (health != null)
                health.Heal(health.maxHealth);
        }
    }
}
