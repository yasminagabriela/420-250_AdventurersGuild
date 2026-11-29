using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Point de départ du joueur dans le niveau.
/// Au lancement : le joueur apparaît ici.
/// Au retour d'un combat : il revient là où il était.
/// </summary>
[DefaultExecutionOrder(-100)]   // avant les autres scripts : le joueur est déjà placé quand ils démarrent
public class SpawnPoint : MonoBehaviour
{
    private const string PlayerTag = "Player";
    private const float GizmoRadius = 0.4f;

    [SerializeField] private Transform player;

    private void Awake()
    {
        if (player == null)
            player = FindPlayer();
        if (player == null) return;

        bool returningFromBattle = IsReturningFromBattle(SceneManager.GetActiveScene().name);
        if (!returningFromBattle)
            BattleContext.HasReturnPosition = false;   // position d'une autre scène : on l'ignore

        MovePlayerTo(returningFromBattle ? BattleContext.PlayerReturnPosition : transform.position);
    }

    private static Transform FindPlayer()
    {
        GameObject found = GameObject.FindGameObjectWithTag(PlayerTag);
        return found != null ? found.transform : null;
    }

    private static bool IsReturningFromBattle(string sceneName)
    {
        return BattleContext.HasReturnPosition && BattleContext.ReturnSceneName == sceneName;
    }

    private void MovePlayerTo(Vector3 position)
    {
        position.z = 0f;
        player.position = position;

        // Le Rigidbody2D doit aussi être déplacé, sinon la physique remet l'ancienne position
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null)
            body.position = position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, GizmoRadius);
    }
}
