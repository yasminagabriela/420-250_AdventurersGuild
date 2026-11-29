using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Vue de dessus : ce qui est plus bas à l'écran est dessiné devant.
    /// Mettre isStatic pour les décors qui ne bougent pas (calculé une fois).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class YSort : MonoBehaviour
    {
        private const float OrdersPerUnit = 10f;   // 10 ordres d'affichage par unité de hauteur

        [SerializeField] private int baseOrder = 1000;
        [SerializeField] private float yOffset;
        [SerializeField] private bool isStatic;

        private SpriteRenderer _spriteRenderer;

        /// <summary>Ordre d'affichage : plus y est bas, plus le nombre est grand (devant).</summary>
        public static int ComputeOrder(int baseOrder, float y, float yOffset)
        {
            return baseOrder - Mathf.RoundToInt((y + yOffset) * OrdersPerUnit);
        }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            ApplyOrder();
        }

        private void LateUpdate()
        {
            if (!isStatic)
                ApplyOrder();
        }

        private void ApplyOrder()
        {
            _spriteRenderer.sortingOrder = ComputeOrder(baseOrder, transform.position.y, yOffset);
        }
    }
}
