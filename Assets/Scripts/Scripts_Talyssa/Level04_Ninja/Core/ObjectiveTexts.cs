using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Les textes affichés pour chaque objectif (classe de données sérialisée, visible dans l'Inspector).
    /// Dans le texte des ennemis, {0} = ennemis vaincus et {1} = nombre total.
    /// </summary>
    [System.Serializable]
    public class ObjectiveTexts
    {
        [TextArea(1, 2)] public string talkToHermit = "Objectif 1 : Parlez à l'ermite du kiosque doré.";
        [TextArea(1, 2)] public string defeatEnemies = "Objectif 2 : Tuez tous les ennemis avant le boss final ({0}/{1}).";
        [TextArea(1, 2)] public string defeatBoss = "Objectif 3 : Tous les ennemis sont vaincus ! Battez le boss final : la sirène.";
        [TextArea(1, 2)] public string talkToFairy = "Objectif 4 : Parlez à la fée Lumi sur l'île de l'arbre rose.";

        /// <summary>Texte de l'étape demandée, avec le compteur d'ennemis.</summary>
        public string For(ObjectiveStep step, int defeatedEnemies, int totalEnemies)
        {
            switch (step)
            {
                case ObjectiveStep.TalkToHermit:
                    return talkToHermit;
                case ObjectiveStep.DefeatEnemies:
                    return string.Format(defeatEnemies, defeatedEnemies, totalEnemies);
                case ObjectiveStep.DefeatBoss:
                    return defeatBoss;
                default:
                    return talkToFairy;
            }
        }
    }
}
