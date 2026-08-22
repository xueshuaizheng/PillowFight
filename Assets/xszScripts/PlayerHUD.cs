using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player")]
    public int playerId = 1;

    [Header("Hold UI")]
    [SerializeField] private Image pillowIcon;

    [Header("Health UI")]
    [SerializeField] private PlayerHealthUI playerHealthUI;

    [Header("Data")]
    [SerializeField] private PillowUIDataList pillowUIDataList;

    private PillowType currentPillowType = PillowType.None;

    private void Start()
    {
        SetHoldState(PillowType.None);
        SetHealth(3);
    }

    public void SetHoldState(PillowType pillowType)
    {
        currentPillowType = pillowType;
        bool isHolding = pillowType != PillowType.None;

        if (!isHolding)
        {
            if (pillowIcon != null)
            {
                pillowIcon.sprite = null;
                pillowIcon.gameObject.SetActive(false);
            }
            return;
        }

        PillowUIData data = pillowUIDataList != null ? pillowUIDataList.Get(pillowType) : null;

        if (pillowIcon != null)
        {
            pillowIcon.gameObject.SetActive(true);
            pillowIcon.sprite = data != null ? data.icon : null;
        }
    }

    public void ShowPickup(PillowType pillowType)
    {
        SetHoldState(pillowType);
    }

    public void ShowThrow()
    {
        SetHoldState(PillowType.None);
    }

    public void SetHealth(int health)
    {
        if (playerHealthUI != null)
        {
            playerHealthUI.SetHealth(health);
        }
    }
}