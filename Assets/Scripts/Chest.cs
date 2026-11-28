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

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (Inventory.RamassesIds.Contains(chestId))
            spriteRenderer.sprite = openSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerNearby = false;
    }

    private void Update()
    {
        if (!playerNearby) return;
        if (Inventory.RamassesIds.Contains(chestId)) return;
        if (!Keyboard.current.eKey.wasPressedThisFrame) return;

        if (Inventory.RetirerItem(keyItem))
        {
            Inventory.AjouterItem(reward);
            Inventory.RamassesIds.Add(chestId);
            spriteRenderer.sprite = openSprite;
        }
    }
}
