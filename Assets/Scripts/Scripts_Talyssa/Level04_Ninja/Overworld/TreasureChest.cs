using UnityEngine;
using UnityEngine.SceneManagement;

namespace AdventurersGuild
{
    /// <summary>
    /// Coffre qui s'ouvre une seule fois, joue un son et met des objets (ex. 2 Potions)
    /// dans la barre d'inventaire de l'équipe.
    /// </summary>
    public class TreasureChest : Interactable
    {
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

        private string Flag => $"chest:{SceneManager.GetActiveScene().name}:{name}";
        private bool IsOpened => UsedFlags.Contains(Flag);

        protected override void Start()
        {
            base.Start();
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = IsOpened ? openSprite : closedSprite;
        }

        protected override bool CanInteract => !IsOpened;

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
                DialogueBox.Show("", new[] { "Tu ouvres le coffre...", "Ton inventaire est plein ! Reviens plus tard." });
                return;
            }

            UsedFlags.Add(Flag);
            spriteRenderer.sprite = openSprite;
            PlayOpenSound();

            string nom = string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName;
            string quoi = itemCount > 1 ? $"{itemCount} {nom}s" : $"1 {nom}";
            DialogueBox.Show("", new[] { "Tu ouvres le coffre...", $"Tu trouves {quoi} !" });
        }

        private void PlayOpenSound()
        {
            if (openSound == null) return;
            // joué à la position de la caméra (là où est l'Audio Listener) -> volume plein
            Vector3 where = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(openSound, where, volume);
        }
    }
}