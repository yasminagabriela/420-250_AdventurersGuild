using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// À mettre sur le boss (la sirène), à côté de son BattleTrigger.
    /// Tant qu'il reste des ennemis, le collider du combat est désactivé : on ne peut pas l'affronter.
    /// Quand le joueur s'approche, un message lui dit combien d'ennemis il reste.
    /// </summary>
    public class BossGate : MonoBehaviour
    {
        [SerializeField] private ObjectiveTracker objectives;
        [Tooltip("Le collider (Is Trigger) qui lance le combat. Vide = celui de cet objet.")]
        [SerializeField] private Collider2D battleCollider;

        [Header("Message quand le boss est bloqué")]
        [SerializeField] private float warningRadius = 1.6f;
        [SerializeField] private string speakerName = "Sirène";
        [Tooltip("{0} = nombre d'ennemis qui restent.")]
        [TextArea(2, 3)]
        [SerializeField]
        private string lockedMessage =
            "Hi hi hi... La magie de la forêt me protège ! Reviens quand tu auras vaincu les {0} ennemis qui restent.";

        private Transform _player;
        private bool _warningShown;

        private bool IsUnlocked => objectives == null || objectives.IsBossUnlocked;

        private void Awake()
        {
            if (battleCollider == null)
                battleCollider = GetComponent<Collider2D>();
        }

        private void Start()
        {
            _player = PlayerLocator.FindTransform();
        }

        private void Update()
        {
            if (battleCollider != null)
                battleCollider.enabled = IsUnlocked;

            if (!IsUnlocked)
                WarnPlayerWhenClose();
        }

        // Le message s'affiche une fois à chaque fois que le joueur s'approche.
        private void WarnPlayerWhenClose()
        {
            bool close = IsPlayerClose();
            if (close && !_warningShown && !DialogueBox.IsOpen)
            {
                _warningShown = true;
                DialogueBox.Show(speakerName, new[] { string.Format(lockedMessage, objectives.RemainingEnemies) });
            }
            else if (!close)
            {
                _warningShown = false;
            }
        }

        private bool IsPlayerClose()
        {
            return _player != null
                && Vector2.Distance(_player.position, transform.position) <= warningRadius;
        }
    }
}
