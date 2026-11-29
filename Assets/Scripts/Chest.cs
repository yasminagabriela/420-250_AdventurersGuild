using UnityEngine;
using UnityEngine.InputSystem;

public class Chest : MonoBehaviour
{
    [SerializeField] private ItemData keyItem;
    [SerializeField] private ItemData reward;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private string chestId = "chest_0";
    private bool playerNearby;
    private SpriteRenderer spriteRenderer;


    // Récupérer le Sprite Renderer du coffre
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Afficher le sprite du coffre ouvert s'il n'a pas déja été ramassé
    private void Start()
    {
        if (Inventory.RamassesIds.Contains(chestId))
            spriteRenderer.sprite = openSprite;
    }

    // Détecte si le joueur est entré dans la zone de collision du coffre
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = true;
    }

    // Détecte si le joueur est sortit dans la zone de collision du coffre
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = false;
    }

    /* Si le joueur est dans la zone de collision, l'ID du coffre n'est pas dans la liste, et la touche E a été appuyée :
     * Retirer la clé de l'inventaire;
     * Ajouter l'item du coffre dans l'inventaire;
     * Ajouter l'ID du coffre dans la liste;
     * Afficher le sprite du coffre ouvert */
    private void Update()
    {
        if (!playerNearby) return;
        if (Inventory.RamassesIds.Contains(chestId)) return;
        if (!Keyboard.current.enterKey.wasPressedThisFrame) return;

        if (Inventory.RetirerItem(keyItem))
        {
            Inventory.AjouterItem(reward);
            Inventory.RamassesIds.Add(chestId);
            spriteRenderer.sprite = openSprite;
        }
    }
}
