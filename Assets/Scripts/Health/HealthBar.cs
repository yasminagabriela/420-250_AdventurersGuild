using UnityEngine;
using UnityEngine.UI;


public class HealthBar : MonoBehaviour
{
    [SerializeField] private HealthManager target;
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] sprites;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) target = player.GetComponent<HealthManager>();
        }
    }

    private void Update()
    {
        if (target == null) return;

        float ratio = (float)target.currentHealth / target.maxHealth;
        int index = Mathf.RoundToInt(ratio * (sprites.Length - 1));
        image.sprite = sprites[index];
    }
}