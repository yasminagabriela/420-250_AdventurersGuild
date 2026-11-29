using TMPro;
using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// HUD du niveau 4 (uGUI + TextMeshPro, comme au cours 20) :
    /// le titre du niveau au début, puis l'objectif actuel en bas de l'écran.
    /// Les PV sont affichés par la HealthBarUI de l'équipe.
    /// </summary>
    public class OverworldHud : MonoBehaviour
    {
        [Header("Textes (TextMeshPro dans le Canvas)")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text objectiveText;

        [Header("Titre du niveau")]
        [SerializeField] private string levelTitle = "Niveau 4 — La Forêt Lumineuse";
        [SerializeField] private float titleDuration = 4f;

        [Header("Objectifs")]
        [SerializeField] private ObjectiveTracker objectives;
        [SerializeField] private ObjectiveTexts texts = new ObjectiveTexts();

        private float _titleHideTime;

        private void Start()
        {
            ShowTitle();
        }

        private void Update()
        {
            bool hudVisible = !DialogueBox.IsOpen && Time.timeScale > 0f;   // caché pendant dialogue / pause / victoire
            UpdateTitle(hudVisible);
            UpdateObjective(hudVisible);
        }

        // Le titre s'affiche seulement quand on arrive dans le niveau (pas au retour d'un combat).
        private void ShowTitle()
        {
            if (titleText == null) return;
            titleText.text = levelTitle;
            _titleHideTime = BattleContext.HasReturnPosition ? 0f : Time.time + titleDuration;
        }

        private void UpdateTitle(bool hudVisible)
        {
            if (titleText != null)
                titleText.enabled = hudVisible && Time.time < _titleHideTime;
        }

        private void UpdateObjective(bool hudVisible)
        {
            if (objectiveText == null || objectives == null) return;

            objectiveText.enabled = hudVisible;
            objectiveText.text = texts.For(objectives.CurrentStep, objectives.DefeatedEnemies, objectives.TotalEnemies);
        }
    }
}
