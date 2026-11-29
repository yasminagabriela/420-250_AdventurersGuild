using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>Flotte doucement autour de sa position (papillons, fée, feu follet).</summary>
    public class FloatAround : MonoBehaviour
    {
        private const float VerticalFrequency = 2.1f;   // monte et descend plus vite qu'il ne va de côté
        private const float MaxRandomPhase = 10f;
        private const float FlipThreshold = 0.0005f;

        [SerializeField] private Vector2 amplitude = new Vector2(0.6f, 0.25f);
        [SerializeField] private float speed = 1.2f;
        [SerializeField] private bool flipWithDirection = true;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Vector3 _origin;
        private float _phase;
        private float _lastX;

        /// <summary>Décalage par rapport à la position de départ au temps t.</summary>
        public static Vector3 FloatOffset(float t, Vector2 amplitude)
        {
            return new Vector3(Mathf.Sin(t) * amplitude.x, Mathf.Sin(t * VerticalFrequency) * amplitude.y, 0f);
        }

        private void Start()
        {
            _origin = transform.localPosition;
            _phase = Random.value * MaxRandomPhase;   // chaque objet flotte différemment
            _lastX = _origin.x;
        }

        private void Update()
        {
            Vector3 position = _origin + FloatOffset(Time.time * speed + _phase, amplitude);
            transform.localPosition = position;
            FaceMovement(position.x);
            _lastX = position.x;
        }

        private void FaceMovement(float x)
        {
            if (flipWithDirection && spriteRenderer != null && Mathf.Abs(x - _lastX) > FlipThreshold)
                spriteRenderer.flipX = x < _lastX;
        }
    }
}
