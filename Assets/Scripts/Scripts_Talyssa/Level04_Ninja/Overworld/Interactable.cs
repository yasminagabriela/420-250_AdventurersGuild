using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Base pour tout ce qu'on utilise avec E / Espace / Entrée quand on est à côté (PNJ, coffre...).
    /// Seul l'objet le plus proche du joueur réagit. Une bulle "E" s'affiche au-dessus de lui.
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        private const string PromptLetter = "E";
        private const float PromptSize = 18f;
        private const float PromptBobSpeed = 5f;
        private const float PromptBobHeight = 1.5f;

        [SerializeField] protected float interactRadius = 1.3f;
        [SerializeField] protected Vector3 promptOffset = new Vector3(0f, 0.9f, 0f);

        // Objet le plus proche du joueur : partagé par tous les Interactable (static).
        private static Interactable _closest;
        private Transform _player;

        protected bool PlayerInRange { get; private set; }

        /// <summary>Les sous-classes disent si on peut encore les utiliser (ex. coffre déjà ouvert = non).</summary>
        protected virtual bool CanInteract => true;

        /// <summary>Ce qui se passe quand le joueur appuie sur la touche d'interaction.</summary>
        protected abstract void Interact();

        private bool IsClosest => _closest == this;

        private static bool IsGameFrozen => Time.timeScale == 0f;   // pause ou écran de victoire

        private bool CanShowPrompt => IsClosest && CanInteract && !DialogueBox.IsOpen && !IsGameFrozen;

        protected virtual void Start()
        {
            _player = PlayerLocator.FindTransform();
        }

        protected virtual void Update()
        {
            if (_player == null) return;

            float distance = DistanceToPlayer();
            PlayerInRange = distance <= interactRadius;
            UpdateClosest(distance);

            if (CanShowPrompt && !ClosedDialogueThisFrame() && GameInput.Interact)
                Interact();
        }

        private float DistanceToPlayer()
        {
            return Vector2.Distance(_player.position, transform.position);
        }

        // Garde seulement l'objet le plus proche du joueur.
        private void UpdateClosest(float distance)
        {
            if (PlayerInRange && IsCloserThanCurrentClosest(distance))
                _closest = this;
            else if (!PlayerInRange && IsClosest)
                _closest = null;
        }

        private bool IsCloserThanCurrentClosest(float distance)
        {
            return _closest == null
                || !_closest.PlayerInRange
                || distance < _closest.DistanceToPlayer();
        }

        // Évite de rouvrir un dialogue avec la touche qui vient de le fermer.
        private static bool ClosedDialogueThisFrame()
        {
            return Time.frameCount == DialogueBox.LastClosedFrame;
        }

        protected virtual void OnGUI()
        {
            if (CanShowPrompt)
                DrawPrompt();
        }

        private void DrawPrompt()
        {
            Vector2 position = PixelGUI.WorldToVirtual(transform.position + promptOffset);
            float bob = Mathf.Sin(Time.time * PromptBobSpeed) * PromptBobHeight;
            Rect box = new Rect(position.x - PromptSize / 2f, position.y - PromptSize + bob, PromptSize, PromptSize);
            PixelGUI.Window(box);
            PixelGUI.Text(box, PromptLetter, 11, PixelGUI.Highlight, TextAnchor.MiddleCenter, false);
        }
    }
}
