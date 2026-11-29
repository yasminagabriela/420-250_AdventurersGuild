using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Animation image par image très simple (sans Animator) pour les animaux, PNJ et décors.
    /// Mettre Moving = true pour jouer les images de marche.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        private const int MaxRandomStartFrame = 8;
        private const float MinFramesPerSecond = 0.01f;

        [SerializeField] private Sprite[] idleFrames;
        [SerializeField] private Sprite[] moveFrames;
        [SerializeField] private float framesPerSecond = 3f;
        [Tooltip("Pause aléatoire sur la 1re image (ex. le hibou qui cligne des yeux de temps en temps).")]
        [SerializeField] private Vector2 holdFirstFrame = Vector2.zero;

        public bool Moving { get; set; }

        private SpriteRenderer _spriteRenderer;
        private float _timer;
        private float _hold;
        private int _frame;

        private float FrameDuration => 1f / Mathf.Max(MinFramesPerSecond, framesPerSecond);

        private Sprite[] CurrentFrames =>
            Moving && moveFrames != null && moveFrames.Length > 0 ? moveFrames : idleFrames;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            // départ au hasard : les animaux du même type ne bougent pas tous ensemble
            _frame = Random.Range(0, MaxRandomStartFrame);
            _timer = Random.value * FrameDuration;
        }

        private void Update()
        {
            Sprite[] frames = CurrentFrames;
            if (frames == null || frames.Length == 0) return;

            if (_hold > 0f)
            {
                _hold -= Time.deltaTime;
                return;
            }

            _timer += Time.deltaTime;
            if (_timer >= FrameDuration)
                ShowNextFrame(frames);
        }

        private void ShowNextFrame(Sprite[] frames)
        {
            _timer = 0f;
            _frame = (_frame + 1) % frames.Length;
            _spriteRenderer.sprite = frames[_frame];

            if (_frame == 0 && holdFirstFrame.y > 0f)
                _hold = Random.Range(holdFirstFrame.x, holdFirstFrame.y);
        }
    }
}
