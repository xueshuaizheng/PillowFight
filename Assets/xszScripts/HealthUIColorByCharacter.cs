using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(5000)]
public class HealthUIColorByCharacter : MonoBehaviour
{
    [System.Serializable]
    public class PlayerHealthSlot
    {
        [Header("整个槽位根物体，例如 P1Slot / P2Slot / P3Slot / P4Slot")]
        public GameObject slotRoot;

        [Header("这个槽位的血量逻辑 UI")]
        public PlayerHealthUI healthUI;

        [Header("P1 / P2 / P3 / P4 图片")]
        public Image playerLabelImage;

        [Header("枕头底图")]
        public Image pillowImage;
    }

    [System.Serializable]
    public class PlayerNumberSprites
    {
        [Tooltip("Element 0=蓝色B, 1=绿色G, 2=橙色O, 3=红色R")]
        public Sprite[] spritesByColor = new Sprite[4];
    }

    [Header("固定位置 UI 槽位")]
    [Tooltip("Element 0=P1左上，Element 1=P2右上，Element 2=P3左下，Element 3=P4右下")]
    [SerializeField] private PlayerHealthSlot[] slots = new PlayerHealthSlot[4];

    [Header("P字图片，按 P1/P2/P3/P4 分组")]
    [Tooltip("Element 0=P1组，Element 1=P2组，Element 2=P3组，Element 3=P4组")]
    [SerializeField] private PlayerNumberSprites[] playerNumberSprites = new PlayerNumberSprites[4];

    [Header("枕头图片")]
    [Tooltip("Element 0=蓝色B, 1=绿色G, 2=橙色O, 3=红色R")]
    [SerializeField] private Sprite[] pillowSpritesByColor = new Sprite[4];

    [Header("满血图片")]
    [Tooltip("Element 0=蓝色B, 1=绿色G, 2=橙色O, 3=红色R")]
    [SerializeField] private Sprite[] fullHeartSpritesByColor = new Sprite[4];

    [Header("空血图片")]
    [SerializeField] private Sprite emptyHeartSprite;

    [Header("颜色索引映射")]
    [Tooltip("角色 prefabIndex 对应颜色索引。你的角色顺序如果是 O,G,B,R，就填 2,1,0,3")]
    [SerializeField] private int[] prefabIndexToColorIndex = new int[4] { 2, 1, 0, 3 };

    [Header("选项")]
    [SerializeField] private bool hideUnusedUI = true;

    [Tooltip("进入关卡后连续纠正多少帧，防止其他绑定脚本后执行导致 UI 又被改回去")]
    [SerializeField] private int retryFrames = 60;

    private const int MaxPlayers = 4;

    private static readonly FieldInfo FullHeartField = typeof(PlayerHealthUI).GetField(
        "fullHeartSprite",
        BindingFlags.Instance | BindingFlags.NonPublic
    );

    private static readonly FieldInfo EmptyHeartField = typeof(PlayerHealthUI).GetField(
        "emptyHeartSprite",
        BindingFlags.Instance | BindingFlags.NonPublic
    );

    private static readonly FieldInfo PlayerCurrentHeartsField = typeof(PlayerHealth).GetField(
        "currentHearts",
        BindingFlags.Instance | BindingFlags.NonPublic
    );

    private IEnumerator Start()
    {
        yield return null;

        for (int i = 0; i < retryFrames; i++)
        {
            ApplyUI();
            yield return null;
        }

        ApplyUI();
    }

    private void ApplyUI()
    {
        if (slots == null || slots.Length == 0)
        {
            Debug.LogWarning("[HealthUIColorByCharacter] slots 没有配置。");
            return;
        }

        if (GameData.players == null || GameData.players.Count == 0)
        {
            HideAllSlotsIfNeeded();
            Debug.LogWarning("[HealthUIColorByCharacter] GameData.players 为空，Lobby 数据没有传到关卡。");
            return;
        }

        PlayerHealth[] allHealth = FindObjectsOfType<PlayerHealth>(true);

        HideAllSlotsIfNeeded();

        foreach (KeyValuePair<int, GameData.PlayerInfo> pair in GameData.players)
        {
            int deviceId = pair.Key;
            GameData.PlayerInfo info = pair.Value;

            int playerNumber = info.playerNumber;
            int prefabIndex = info.prefabIndex;

            if (playerNumber < 1 || playerNumber > MaxPlayers)
            {
                Debug.LogWarning($"[HealthUIColorByCharacter] deviceId={deviceId} 的 playerNumber={playerNumber} 不合法。");
                continue;
            }

            int slotIndex = playerNumber - 1;

            if (slotIndex < 0 || slotIndex >= slots.Length)
            {
                Debug.LogWarning($"[HealthUIColorByCharacter] P{playerNumber} 没有对应的 slots[{slotIndex}]。");
                continue;
            }

            PlayerHealthSlot slot = slots[slotIndex];

            if (slot == null || slot.healthUI == null)
            {
                Debug.LogWarning($"[HealthUIColorByCharacter] P{playerNumber} 的 slot 或 healthUI 没有配置。");
                continue;
            }

            int colorIndex = GetColorIndex(prefabIndex);

            ShowSlot(slot);

            ApplyPlayerLabel(slot, slotIndex, colorIndex);
            ApplyPillow(slot, colorIndex);
            ApplyHeartSprite(slot.healthUI, colorIndex);

            PlayerHealth targetHealth = FindHealthByDeviceId(allHealth, deviceId);

            if (targetHealth != null)
            {
                targetHealth.deviceId = deviceId;
                targetHealth.healthUI = slot.healthUI;

                int currentHealth = GetCurrentHealth(targetHealth);
                slot.healthUI.SetHealth(currentHealth);
            }
            else
            {
                slot.healthUI.SetHealth(3);
            }

            Debug.Log($"[HealthUIColorByCharacter] P{playerNumber} 显示成功：deviceId={deviceId}, prefabIndex={prefabIndex}, colorIndex={colorIndex}");
        }
    }

    private void ShowSlot(PlayerHealthSlot slot)
    {
        if (slot == null) return;

        GameObject root = slot.slotRoot;

        if (root == null && slot.healthUI != null && slot.healthUI.transform.parent != null)
        {
            root = slot.healthUI.transform.parent.gameObject;
        }

        if (root != null)
        {
            root.SetActive(true);
        }

        if (slot.healthUI != null)
        {
            slot.healthUI.gameObject.SetActive(true);
        }

        if (slot.playerLabelImage != null)
        {
            slot.playerLabelImage.gameObject.SetActive(true);
            slot.playerLabelImage.enabled = true;
            slot.playerLabelImage.preserveAspect = true;
        }

        if (slot.pillowImage != null)
        {
            slot.pillowImage.gameObject.SetActive(true);
            slot.pillowImage.enabled = true;
            slot.pillowImage.preserveAspect = true;

            // 枕头底图放到最底层，避免挡住 P 字和血量。
            slot.pillowImage.transform.SetAsFirstSibling();
        }

        if (slot.playerLabelImage != null)
        {
            slot.playerLabelImage.transform.SetAsLastSibling();
        }

        if (slot.healthUI != null)
        {
            slot.healthUI.transform.SetAsLastSibling();
        }
    }

    private int GetColorIndex(int prefabIndex)
    {
        if (prefabIndexToColorIndex == null ||
            prefabIndex < 0 ||
            prefabIndex >= prefabIndexToColorIndex.Length)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] prefabIndex={prefabIndex} 没有颜色映射，默认使用 0。");
            return 0;
        }

        int colorIndex = prefabIndexToColorIndex[prefabIndex];

        if (colorIndex < 0 || colorIndex > 3)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] prefabIndexToColorIndex[{prefabIndex}]={colorIndex} 不合法，默认使用 0。");
            return 0;
        }

        return colorIndex;
    }

    private void ApplyPlayerLabel(PlayerHealthSlot slot, int playerIndex, int colorIndex)
    {
        if (slot.playerLabelImage == null) return;

        Sprite sprite = GetPlayerLabelSprite(playerIndex, colorIndex);

        if (sprite == null)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] P{playerIndex + 1} 的颜色索引 {colorIndex} 没有 P 字图片。");
            return;
        }

        slot.playerLabelImage.sprite = sprite;
        slot.playerLabelImage.enabled = true;
        slot.playerLabelImage.gameObject.SetActive(true);
        slot.playerLabelImage.preserveAspect = true;
    }

    private Sprite GetPlayerLabelSprite(int playerIndex, int colorIndex)
    {
        if (playerNumberSprites == null ||
            playerIndex < 0 ||
            playerIndex >= playerNumberSprites.Length)
        {
            return null;
        }

        PlayerNumberSprites group = playerNumberSprites[playerIndex];

        if (group == null ||
            group.spritesByColor == null ||
            colorIndex < 0 ||
            colorIndex >= group.spritesByColor.Length)
        {
            return null;
        }

        return group.spritesByColor[colorIndex];
    }

    private void ApplyPillow(PlayerHealthSlot slot, int colorIndex)
    {
        if (slot.pillowImage == null) return;

        if (pillowSpritesByColor == null ||
            colorIndex < 0 ||
            colorIndex >= pillowSpritesByColor.Length)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] 颜色索引 {colorIndex} 没有枕头图片。");
            return;
        }

        Sprite sprite = pillowSpritesByColor[colorIndex];

        if (sprite == null)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] pillowSpritesByColor[{colorIndex}] 没有拖图片。");
            return;
        }

        slot.pillowImage.sprite = sprite;
        slot.pillowImage.enabled = true;
        slot.pillowImage.gameObject.SetActive(true);
        slot.pillowImage.preserveAspect = true;
    }

    private void ApplyHeartSprite(PlayerHealthUI ui, int colorIndex)
    {
        if (ui == null) return;

        if (fullHeartSpritesByColor == null ||
            colorIndex < 0 ||
            colorIndex >= fullHeartSpritesByColor.Length)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] 颜色索引 {colorIndex} 没有满血图片。");
            return;
        }

        Sprite fullSprite = fullHeartSpritesByColor[colorIndex];

        if (fullSprite == null)
        {
            Debug.LogWarning($"[HealthUIColorByCharacter] fullHeartSpritesByColor[{colorIndex}] 没有拖图片。");
            return;
        }

        FullHeartField?.SetValue(ui, fullSprite);

        if (emptyHeartSprite != null)
        {
            EmptyHeartField?.SetValue(ui, emptyHeartSprite);
        }
    }

    private PlayerHealth FindHealthByDeviceId(PlayerHealth[] allHealth, int deviceId)
    {
        if (allHealth == null) return null;

        foreach (PlayerHealth health in allHealth)
        {
            if (health == null) continue;

            if (health.deviceId == deviceId)
            {
                return health;
            }
        }

        return null;
    }

    private int GetCurrentHealth(PlayerHealth health)
    {
        if (health == null) return 3;

        if (PlayerCurrentHeartsField != null)
        {
            object value = PlayerCurrentHeartsField.GetValue(health);

            if (value is int currentHealth)
            {
                return currentHealth;
            }
        }

        return 3;
    }

    private void HideAllSlotsIfNeeded()
    {
        if (!hideUnusedUI || slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            PlayerHealthSlot slot = slots[i];

            if (slot == null) continue;

            GameObject root = slot.slotRoot;

            if (root == null && slot.healthUI != null && slot.healthUI.transform.parent != null)
            {
                root = slot.healthUI.transform.parent.gameObject;
            }

            if (root != null)
            {
                root.SetActive(false);
                continue;
            }

            if (slot.healthUI != null)
            {
                slot.healthUI.gameObject.SetActive(false);
            }

            if (slot.playerLabelImage != null)
            {
                slot.playerLabelImage.gameObject.SetActive(false);
            }

            if (slot.pillowImage != null)
            {
                slot.pillowImage.gameObject.SetActive(false);
            }
        }
    }
}