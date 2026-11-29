using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>Retrouve le joueur de la scène (GameObject avec le tag Player).</summary>
    public static class PlayerLocator
    {
        public const string PlayerTag = "Player";

        public static Transform FindTransform()
        {
            GameObject player = GameObject.FindGameObjectWithTag(PlayerTag);
            return player != null ? player.transform : null;
        }

        /// <summary>Le HealthManager du joueur (code de l'équipe), ou null.</summary>
        public static HealthManager FindHealth()
        {
            Transform player = FindTransform();
            return player != null ? player.GetComponent<HealthManager>() : null;
        }
    }
}
