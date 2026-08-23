
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class LobbyPlayer : MonoBehaviour
{
    public int myPlayerIndex;
    public int selectedIndex = 0;

    [Header("状态标记")]
    public bool isReady = false;  // 重新启用！用来判断这个人是不是准备好了
    public bool isUsingKeyboard;
    public bool isUsingGamepad;

    private InputDevice myDevice;
    public int myDeviceId;

    private GameObject myPanel;
    private Image myCharacterImage;
    private TextMeshProUGUI myStatusText;

    [Header("角色头像库")]
    public Sprite[] characterSprites;
    private bool canChange = true;
    private float readyInputAllowedAt;

    void Start()
    {
        PlayerInput pInput = GetComponent<PlayerInput>();
        if (pInput == null || pInput.devices.Count == 0)
        {
            Debug.LogError("LobbyPlayer requires a PlayerInput with a paired device.");
            enabled = false;
            return;
        }

        myPlayerIndex = pInput.playerIndex;
        myDevice = pInput.devices[0];
        myDeviceId = myDevice.deviceId;
        readyInputAllowedAt = Time.unscaledTime + 0.35f;

        isUsingKeyboard = myDevice is Keyboard;
        isUsingGamepad = myDevice is Gamepad;

        myPanel = LobbyManager.Instance.uiPanels[myPlayerIndex];
        myCharacterImage = LobbyManager.Instance.uiImages[myPlayerIndex];
        myStatusText = LobbyManager.Instance.uiTexts[myPlayerIndex];

        myPanel.SetActive(true);
        myStatusText.text = "Choosing...";
        myStatusText.color = Color.white;
        UpdateUI();

        // 向大厅管家报到
        LobbyManager.Instance.RegisterPlayer(this);
    }

    void OnMove(InputValue value)
    {
        // 如果已经点过准备了，直接无视移动指令（锁死画面）
        if (isReady) return;

        Vector2 input = value.Get<Vector2>();

        if (Mathf.Abs(input.x) > 0.5f)
        {
            if (canChange)
            {
                if (input.x > 0.5f) ChangeSelection(1);
                else if (input.x < -0.5f) ChangeSelection(-1);
                canChange = false;
            }
        }
        else
        {
            canChange = true;
        }
    }

    void ChangeSelection(int direction)
    {
        if (characterSprites == null || characterSprites.Length == 0) return;
        selectedIndex += direction;
        if (selectedIndex >= characterSprites.Length) selectedIndex = 0;
        if (selectedIndex < 0) selectedIndex = characterSprites.Length - 1;
        UpdateUI();
    }

    // ====== 【核心修改】每个人自己按准备 ======
    void OnJoin()
    {
        // Do not let the same button press both join and instantly ready a player.
        if (Time.unscaledTime < readyInputAllowedAt) return;

        // 如果还没准备，就执行准备逻辑
        if (!isReady)
        {
            isReady = true; // 锁死自己的状态
            myStatusText.text = "Ready!";
            myStatusText.color = Color.green;

            // 打包自己的数据
            GameData.PlayerInfo info = new GameData.PlayerInfo
            {
                device = myDevice,
                isKeyboard = isUsingKeyboard,
                deviceId = myDeviceId,
                playerNumber = myPlayerIndex + 1,
                prefabIndex = selectedIndex
            };

            // 把自己的数据存进字典（以 myDeviceId 为键）
            if (!GameData.players.ContainsKey(myDeviceId))
            {
                GameData.players.Add(myDeviceId, info);
            }
            else
            {
                GameData.players[myDeviceId] = info;
            }

            Debug.Log($"玩家 {myPlayerIndex + 1} 已准备！数据已录入字典。");

            // 呼叫管家去检查是不是所有人都准备了
            if (LobbyManager.Instance != null)
            {
                LobbyManager.Instance.CheckAllReady();
            }
        }
    }

    void OnDeviceLost()
    {
        Debug.LogWarning($"设备 {myDeviceId} 断联！重置大厅！");
        GameData.CleanLobby();
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (characterSprites != null && characterSprites.Length > 0 && myCharacterImage != null)
        {
            myCharacterImage.sprite = characterSprites[selectedIndex];
        }
    }
}
