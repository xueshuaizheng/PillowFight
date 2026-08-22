using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Heart Images")]
    [SerializeField] private Image heart1;
    [SerializeField] private Image heart2;
    [SerializeField] private Image heart3;

    [Header("Sprites")]
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    [Header("Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int currentHealth = 3;

    private void Start()
    {
        RefreshHearts(currentHealth);
    }

    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        RefreshHearts(currentHealth);
    }

    private void RefreshHearts(int health)
    {
        SetHeart(heart1, health >= 1);
        SetHeart(heart2, health >= 2);
        SetHeart(heart3, health >= 3);
    }

    private void SetHeart(Image heartImage, bool isFull)
    {
        if (heartImage == null) return;

        heartImage.sprite = isFull ? fullHeartSprite : emptyHeartSprite;
    }
}