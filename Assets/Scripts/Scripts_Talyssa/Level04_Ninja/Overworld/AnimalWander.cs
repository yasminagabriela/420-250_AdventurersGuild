using System.Collections;
using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Animal qui se promène case par case autour de son point de départ.
    /// Il évite l'eau et les buissons (WalkableMap) et peut fuir le joueur (le renard !).
    /// </summary>
    public class AnimalWander : MonoBehaviour
    {
        private const float FleeSpeedMultiplier = 1.8f;
        private const float ScaredPauseSeconds = 0.05f;
        private const int MaxRandomTries = 6;
        private const float ArrivedDistanceSqr = 0.0001f;

        [SerializeField] private int wanderRadius = 3;
        [SerializeField] private float moveSpeed = 2.5f;
        [SerializeField] private Vector2 pauseRange = new Vector2(0.8f, 2.5f);
        [SerializeField] private bool fleeFromPlayer = true;
        [SerializeField] private float fleeDistance = 2.2f;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private SpriteFlipbook flipbook;

        private static readonly Vector3Int[] Directions =
        {
            Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right
        };

        private Vector3Int _home;
        private Vector3Int _cell;
        private Transform _player;

        /// <summary>Vrai si la case est dans le carré de promenade autour de la maison.</summary>
        public static bool IsInsideZone(Vector3Int cell, Vector3Int home, int radius)
        {
            return Mathf.Abs(cell.x - home.x) <= radius && Mathf.Abs(cell.y - home.y) <= radius;
        }

        private IEnumerator Start()
        {
            yield return null; // laisser WalkableMap s'initialiser
            WalkableMap map = WalkableMap.Instance;
            if (map == null) yield break;

            _player = PlayerLocator.FindTransform();
            SnapToCell(map);
            yield return WanderForever(map);
        }

        private void SnapToCell(WalkableMap map)
        {
            _home = _cell = map.WorldToCell(transform.position);
            transform.position = map.CellCenter(_cell);
        }

        private IEnumerator WanderForever(WalkableMap map)
        {
            while (true)
            {
                Vector3Int next = ChooseNextCell(map);
                if (next != _cell)
                    yield return MoveTo(map, next);
                yield return new WaitForSeconds(NextPauseDuration());
            }
        }

        private bool IsPlayerClose =>
            fleeFromPlayer && _player != null
            && Vector2.Distance(_player.position, transform.position) < fleeDistance;

        private float CurrentSpeed => IsPlayerClose ? moveSpeed * FleeSpeedMultiplier : moveSpeed;

        private float NextPauseDuration()
        {
            return IsPlayerClose ? ScaredPauseSeconds : Random.Range(pauseRange.x, pauseRange.y);
        }

        private Vector3Int ChooseNextCell(WalkableMap map)
        {
            return IsPlayerClose ? ChooseFleeCell(map) : ChooseRandomCell(map);
        }

        // Fuir : la case voisine qui éloigne le plus du joueur.
        private Vector3Int ChooseFleeCell(WalkableMap map)
        {
            Vector3Int best = _cell;
            float bestDistance = Vector2.Distance(_player.position, transform.position);
            foreach (Vector3Int direction in Directions)
            {
                Vector3Int cell = _cell + direction;
                if (!map.IsWalkable(cell)) continue;

                float distance = Vector2.Distance(_player.position, map.CellCenter(cell));
                if (distance > bestDistance)
                {
                    bestDistance = distance;
                    best = cell;
                }
            }
            return best;
        }

        // Se promener : une case voisine au hasard, marchable et pas trop loin de la maison.
        private Vector3Int ChooseRandomCell(WalkableMap map)
        {
            for (int tries = 0; tries < MaxRandomTries; tries++)
            {
                Vector3Int cell = _cell + Directions[Random.Range(0, Directions.Length)];
                if (IsInsideZone(cell, _home, wanderRadius) && map.IsWalkable(cell))
                    return cell;
            }
            return _cell;
        }

        private IEnumerator MoveTo(WalkableMap map, Vector3Int next)
        {
            Vector3 target = map.CellCenter(next);
            FaceTowards(next);
            SetWalking(true);

            while ((transform.position - target).sqrMagnitude > ArrivedDistanceSqr)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, CurrentSpeed * Time.deltaTime);
                yield return null;
            }

            _cell = next;
            SetWalking(false);
        }

        private void FaceTowards(Vector3Int next)
        {
            if (spriteRenderer != null && next.x != _cell.x)
                spriteRenderer.flipX = next.x < _cell.x;
        }

        private void SetWalking(bool walking)
        {
            if (flipbook != null)
                flipbook.Moving = walking;
        }
    }
}
