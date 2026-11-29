using UnityEngine;
using UnityEngine.Tilemaps;

namespace AdventurersGuild
{
    /// <summary>
    /// À mettre sur la Main Camera, à côté de CameraFollow.
    /// Empêche la caméra de sortir de la map (plus de zone noire sur les bords).
    /// </summary>
    [DefaultExecutionOrder(1000)] // passe APRÈS CameraFollow
    [RequireComponent(typeof(Camera))]
    public class CameraClamp : MonoBehaviour
    {
        [Tooltip("Le Tilemap du sol (Grid > Ground).")]
        [SerializeField] private Tilemap ground;

        private Camera _camera;
        private Bounds _mapBounds;

        /// <summary>
        /// Garde une coordonnée entre min et max.
        /// Si la map est plus petite que l'écran (min > max), on centre la caméra sur la map.
        /// </summary>
        public static float ClampAxis(float value, float min, float max, float center)
        {
            return min > max ? center : Mathf.Clamp(value, min, max);
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (ground != null)
                _mapBounds = ComputeMapBounds();
        }

        private void LateUpdate()
        {
            if (ground != null)
                transform.position = ClampToMap(transform.position);
        }

        private Bounds ComputeMapBounds()
        {
            ground.CompressBounds(); // ignore les cases vides autour de la map
            Bounds local = ground.localBounds;
            return new Bounds(ground.transform.TransformPoint(local.center),
                              Vector3.Scale(local.size, ground.transform.lossyScale));
        }

        private Vector3 ClampToMap(Vector3 position)
        {
            float halfHeight = _camera.orthographicSize;
            float halfWidth = halfHeight * _camera.aspect;

            position.x = ClampAxis(position.x, _mapBounds.min.x + halfWidth, _mapBounds.max.x - halfWidth, _mapBounds.center.x);
            position.y = ClampAxis(position.y, _mapBounds.min.y + halfHeight, _mapBounds.max.y - halfHeight, _mapBounds.center.y);
            return position;
        }
    }
}
