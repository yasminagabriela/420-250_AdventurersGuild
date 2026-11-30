using UnityEngine;

namespace AdventurersGuild
{
    /// <summary>
    /// Coffre qui s'ouvre une seule fois, joue un son et met des objets (ex. 2 Potions)
    /// dans la barre d'inventaire de l'équipe.
    /// </summary>
    public class TreasureChest : Interactable
    {
        private const string OpeningLine = "Tu ouvres le coffre...";
        private const string InventoryFullLine = "Ton inventaire est plein ! Reviens plus tard.";

        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private Sprite openSprite;

        [Header("Contenu du coffre")]
        [Tooltip("Objet trouvé dans le coffre (glisser Items/Item_Potion).")]
        [SerializeField] private ItemData item;
        [Tooltip("Combien d'objets.")]
        [SerializeField] private int itemCount = 2;


        [Header("Son (BF-17)")]
        [SerializeField] private AudioClip openSound;
        [Range(0f, 1f)][SerializeField] private float volume = 0.8f;

        [Header("Effet spécial")]
        [SerializeField] private ParticleSystem openEffect;   // prefab ChestSparkle

        private string OpenedFlag => StoryFlags.For("chest", name);

        private bool IsOpened => StoryFlags.Has(OpenedFlag);

        protected override bool CanInteract => !IsOpened;

        /// <summary>Message affiché quand on trouve les objets, ex. "Tu trouves 2 Potions !".</summary>
        public static string FormatFoundMessage(string itemName, int count)
        {
            return count > 1
                ? $"Tu trouves {count} {itemName}s !"
                : $"Tu trouves 1 {itemName} !";
        }

        protected override void Start()
        {
            base.Start();
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            ShowSprite();
        }

        protected override void Interact()
        {
            if (item == null)
            {
                Debug.LogWarning($"[TreasureChest] {name} : aucun objet dans le champ Item.");
                return;
            }

            // Inventaire plein : le coffre reste fermé, on pourra revenir
            if (!Inventory.AjouterItem(item, itemCount))
            {
                DialogueBox.Show("", new[] { OpeningLine, InventoryFullLine });
                return;
            }

            Open();
            DialogueBox.Show("", new[] { OpeningLine, FormatFoundMessage(ItemName, itemCount) });
        }

        private string ItemName => string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName;

        private void Open()
        {
            StoryFlags.Set(OpenedFlag);
            ShowSprite();
            PlayOpenSound();
            PlayOpenEffect();
        }

        private void ShowSprite()
        {
            spriteRenderer.sprite = IsOpened ? openSprite : closedSprite;
        }

        private void PlayOpenSound()
        {
            if (openSound == null) return;
            // joué à la position de la caméra (là où est l'Audio Listener) -> volume plein
            Vector3 where = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(openSound, where, volume);
        }

        private void PlayOpenEffect()
        {
            if (openEffect == null) return;
            // Objet séparé (pas un enfant du coffre) : il se détruit tout seul grâce à Stop Action = Destroy
            Instantiate(openEffect, transform.position, Quaternion.identity);
        }
    }
}
