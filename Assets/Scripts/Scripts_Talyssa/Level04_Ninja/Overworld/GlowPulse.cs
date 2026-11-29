using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace AdventurersGuild
{
    /// <summary>Fait respirer une lumière 2D (fleurs, eau lumineuse, arbre, feu follet).</summary>
    [RequireComponent(typeof(Light2D))]
    public class GlowPulse : MonoBehaviour
    {
        [SerializeField] private float minIntensity = 0.5f;
        [SerializeField] private float maxIntensity = 1.1f;
        [SerializeField] private float speed = 1.5f;

        private Light2D _light;
        private float _phase;

        /// <summary>Intensité entre min et max pour une vague sinusoïdale (sin = -1 à 1).</summary>
        public static float IntensityFor(float sinValue, float min, float max)
        {
            float wave01 = (sinValue + 1f) * 0.5f;   // -1..1 -> 0..1
            return Mathf.Lerp(min, max, wave01);
        }

        private void Awake()
        {
            _light = GetComponent<Light2D>();
            _phase = Random.value * Mathf.PI * 2f;   // les lumières ne respirent pas toutes en même temps
        }

        private void Update()
        {
            _light.intensity = IntensityFor(Mathf.Sin(Time.time * speed + _phase), minIntensity, maxIntensity);
        }
    }
}
