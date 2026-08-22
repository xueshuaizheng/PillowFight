using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class EndSceneResultView : MonoBehaviour
{
    private const int MaxPlayers = 4;

    [System.Serializable]
    private class PlayerNumberSpriteSet
    {
        [Tooltip("Color order must match Victory Sprites: yellow/orange, green, blue, red.")]
        public Sprite[] spritesByColor = new Sprite[MaxPlayers];
    }

    [Header("Legacy Texts")]
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private TextMeshProUGUI nonWinnerText;

    [Header("Result Images")]
    [SerializeField] private Image winnerImage;
    [SerializeField] private Image[] nonWinnerImages;
    [FormerlySerializedAs("characterSprites")]
    [SerializeField] private Sprite[] victorySprites;
    [SerializeField] private Sprite[] defeatSprites;

    [Header("Player Number Images")]
    [SerializeField] private Image winnerPlayerNumberImage;
    [SerializeField] private Image[] nonWinnerPlayerNumberImages;
    [SerializeField] private Vector2 winnerPlayerNumberOffset = new Vector2(0f, -440f);
    [SerializeField] private Vector2 nonWinnerPlayerNumberOffset = new Vector2(0f, -320f);
    [SerializeField] private Vector2 playerNumberImageSize = new Vector2(220f, 130f);

    [Header("Player Number Sprites")]
    [Tooltip("Element 0=P1, 1=P2, 2=P3, 3=P4. Each group color order: yellow/orange, green, blue, red.")]
    [SerializeField] private PlayerNumberSpriteSet[] playerNumberSprites = new PlayerNumberSpriteSet[MaxPlayers];

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        int winnerId = GameData.winnerDeviceId;
        List<int> nonWinnerIds = BuildNonWinnerList(winnerId);

        HideLegacyText(winnerText);
        HideLegacyText(nonWinnerText);

        SetCharacterImage(winnerImage, winnerId, victorySprites);
        SetCharacterImages(nonWinnerImages, nonWinnerIds, defeatSprites);
        SetPlayerNumberImage(
            ref winnerPlayerNumberImage,
            winnerImage,
            winnerId,
            "Image_WinnerPlayerNumber",
            winnerPlayerNumberOffset
        );
        SetPlayerNumberImages(nonWinnerIds);
    }

    private static List<int> BuildNonWinnerList(int winnerId)
    {
        List<int> ids = new List<int>(GameData.nonWinnerDeviceIds);

        if (ids.Count == 0 && winnerId >= 0)
        {
            foreach (int id in GameData.players.Keys)
            {
                if (id != winnerId)
                {
                    ids.Add(id);
                }
            }
        }

        ids.Sort((left, right) => GetPlayerNumber(left).CompareTo(GetPlayerNumber(right)));
        return ids;
    }

    private static void HideLegacyText(TextMeshProUGUI targetText)
    {
        if (targetText == null)
        {
            return;
        }

        targetText.text = string.Empty;
        targetText.gameObject.SetActive(false);
    }

    private static int GetPlayerNumber(int deviceId)
    {
        if (GameData.players.TryGetValue(deviceId, out GameData.PlayerInfo info) && info.playerNumber > 0)
        {
            return info.playerNumber;
        }

        return int.MaxValue;
    }

    private void SetCharacterImages(Image[] targetImages, List<int> deviceIds, Sprite[] sprites)
    {
        if (targetImages == null) return;

        for (int i = 0; i < targetImages.Length; i++)
        {
            int deviceId = deviceIds != null && i < deviceIds.Count ? deviceIds[i] : -1;
            SetCharacterImage(targetImages[i], deviceId, sprites);
        }
    }

    private void SetCharacterImage(Image targetImage, int deviceId, Sprite[] sprites)
    {
        if (targetImage == null) return;

        SetImageSprite(targetImage, GetCharacterSprite(deviceId, sprites), false);
    }

    private void SetPlayerNumberImages(List<int> deviceIds)
    {
        int slotCount = nonWinnerImages != null ? nonWinnerImages.Length : 0;
        if (slotCount == 0)
        {
            return;
        }

        if (nonWinnerPlayerNumberImages == null || nonWinnerPlayerNumberImages.Length < slotCount)
        {
            System.Array.Resize(ref nonWinnerPlayerNumberImages, slotCount);
        }

        for (int i = 0; i < slotCount; i++)
        {
            int deviceId = deviceIds != null && i < deviceIds.Count ? deviceIds[i] : -1;
            Image anchorImage = nonWinnerImages[i];
            string objectName = "Image_NonWinnerPlayerNumber" + (i + 1);

            SetPlayerNumberImage(
                ref nonWinnerPlayerNumberImages[i],
                anchorImage,
                deviceId,
                objectName,
                nonWinnerPlayerNumberOffset
            );
        }
    }

    private void SetPlayerNumberImage(
        ref Image targetImage,
        Image anchorImage,
        int deviceId,
        string objectName,
        Vector2 offset
    )
    {
        if (deviceId < 0)
        {
            SetImageSprite(targetImage, null, true);
            return;
        }

        Image image = GetOrCreatePlayerNumberImage(ref targetImage, anchorImage, objectName, offset);
        SetImageSprite(image, GetPlayerNumberSprite(deviceId), true);
    }

    private Image GetOrCreatePlayerNumberImage(
        ref Image targetImage,
        Image anchorImage,
        string objectName,
        Vector2 offset
    )
    {
        if (targetImage != null)
        {
            return targetImage;
        }

        if (anchorImage == null || anchorImage.rectTransform.parent == null)
        {
            return null;
        }

        RectTransform anchorTransform = anchorImage.rectTransform;
        GameObject numberObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        numberObject.transform.SetParent(anchorTransform.parent, false);
        numberObject.transform.SetAsLastSibling();

        RectTransform numberTransform = numberObject.GetComponent<RectTransform>();
        numberTransform.anchorMin = anchorTransform.anchorMin;
        numberTransform.anchorMax = anchorTransform.anchorMax;
        numberTransform.pivot = anchorTransform.pivot;
        numberTransform.anchoredPosition = anchorTransform.anchoredPosition + offset;
        numberTransform.sizeDelta = playerNumberImageSize;
        numberTransform.localScale = Vector3.one;

        targetImage = numberObject.GetComponent<Image>();
        targetImage.raycastTarget = false;
        return targetImage;
    }

    private void SetImageSprite(Image targetImage, Sprite sprite, bool preserveAspect)
    {
        if (targetImage == null)
        {
            return;
        }

        targetImage.sprite = sprite;
        targetImage.color = Color.white;
        targetImage.preserveAspect = preserveAspect;
        targetImage.enabled = sprite != null;
        targetImage.gameObject.SetActive(sprite != null);
    }

    private Sprite GetCharacterSprite(int deviceId, Sprite[] sprites)
    {
        if (deviceId < 0 || sprites == null) return null;
        if (!GameData.players.TryGetValue(deviceId, out GameData.PlayerInfo info)) return null;
        if (info.prefabIndex < 0 || info.prefabIndex >= sprites.Length) return null;

        return sprites[info.prefabIndex];
    }

    private Sprite GetPlayerNumberSprite(int deviceId)
    {
        if (deviceId < 0) return null;
        if (!GameData.players.TryGetValue(deviceId, out GameData.PlayerInfo info)) return null;

        int playerNumberIndex = info.playerNumber - 1;
        int colorIndex = info.prefabIndex;

        if (playerNumberSprites == null ||
            playerNumberIndex < 0 ||
            playerNumberIndex >= playerNumberSprites.Length)
        {
            return null;
        }

        PlayerNumberSpriteSet spriteSet = playerNumberSprites[playerNumberIndex];
        if (spriteSet == null ||
            spriteSet.spritesByColor == null ||
            colorIndex < 0 ||
            colorIndex >= spriteSet.spritesByColor.Length)
        {
            return null;
        }

        return spriteSet.spritesByColor[colorIndex];
    }
}
