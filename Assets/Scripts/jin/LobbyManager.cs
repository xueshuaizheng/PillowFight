// using UnityEngine;
// using UnityEngine.UI;
// using TMPro; // 引入 TextMeshPro 命名空间
// using UnityEngine.SceneManagement; // 引入场景管理命名空间，用于最后跳转游戏

// public class LobbyManager : MonoBehaviour
// {
//     // 单例模式，方便其他脚本快速呼叫它
//     public static LobbyManager Instance;

//     [Header("UI 引用配置")]
//     [Tooltip("把大厅里那4个隐藏的Panel按1P到4P的顺序拖进来")]
//     public GameObject[] uiPanels; 
    
//     [Tooltip("把这4个Panel里的 Image(头像) 拖进来")]
//     public Image[] uiImages;      
    
//     [Tooltip("把这4个Panel里的 Text(TMP) 拖进来")]
//     public TextMeshProUGUI[] uiTexts; // 完美匹配你的 Text (TMP) 组件

//     [Header("场景跳转配置")]
//     [Tooltip("游玩场景的名称，务必与 Build Settings 中保持一致")]
//     public string gameSceneName = "GameScene";

//     void Awake()
//     {
//         Instance = this;
        
//         // 每次进入大厅时，顺手清空一下旧的账本数据，防止上一局的数据残留
//         if (GameData.players != null)
//         {
//             GameData.players.Clear();
//         }
//     }

//     // 这个方法由 LobbyPlayer 在按下“确认/准备”键时调用
//     public void CheckAllReady()
//     {
//         // 找到当前场景里所有已经生成的玩家替身光标
//         LobbyPlayer[] currentPlayers = FindObjectsOfType<LobbyPlayer>();
        
//         // 如果连1个人都没有（或者只有1个人，如果你要求必须双人以上），直接返回不执行
//         if (currentPlayers.Length < 2) 
//         {
//             Debug.Log("人数不足，至少需要两名玩家加入！");
//             return;
//         }

//         // 挨个检查是不是每个人都准备了
//         bool allReady = true;
//         foreach (var player in currentPlayers)
//         {
//             // 注意：这要求你 LobbyPlayer 脚本里的 isReady 变量必须是 public 的
//             if (!player.isReady) 
//             {
//                 allReady = false;
//                 break; // 只要发现有一个人没准备，就立刻打断检查
//             }
//         }

//         // 如果所有人都准备完毕，加载局内游戏场景！
//         if (allReady)
//         {
//             Debug.Log("所有人已准备完毕！正在加载枕头大战...");
//             SceneManager.LoadScene(gameSceneName);
//         }
//     }
// }
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; 
using UnityEngine.InputSystem;

public class LobbyManager : MonoBehaviour
{
    public static LobbyManager Instance;

    [Header("UI 绑定数组")]
    public GameObject[] uiPanels;
    public Image[] uiImages;
    public TextMeshProUGUI[] uiTexts;

    // 存放当前加入的所有玩家的脚本引用
    private List<LobbyPlayer> activePlayers = new List<LobbyPlayer>();

    void Awake()
    {
        Instance = this;
        GameData.CleanLobby(); 
    }

    void Update()
    {
        // The scene's serialized Join Action can become stale when the input
        // asset is regenerated. Keep joining deterministic at runtime.
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TryJoinDevice(Keyboard.current);
        }

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.leftShoulder.wasPressedThisFrame)
                TryJoinDevice(gamepad);
        }
    }

    private void TryJoinDevice(InputDevice device)
    {
        if (device == null || IsDeviceAlreadyJoined(device)) return;

        PlayerInputManager manager = PlayerInputManager.instance;
        if (manager == null)
        {
            Debug.LogError("LobbyManager could not find PlayerInputManager.");
            return;
        }

        if (manager.maxPlayerCount > 0 && PlayerInput.all.Count >= manager.maxPlayerCount) return;
        manager.JoinPlayer(pairWithDevice: device);
    }

    private static bool IsDeviceAlreadyJoined(InputDevice device)
    {
        foreach (PlayerInput playerInput in PlayerInput.all)
        {
            foreach (InputDevice pairedDevice in playerInput.devices)
            {
                if (pairedDevice.deviceId == device.deviceId) return true;
            }
        }

        return false;
    }

    public void RegisterPlayer(LobbyPlayer player)
    {
        if (!activePlayers.Contains(player))
        {
            activePlayers.Add(player);
        }
    }

    // ====== 【核心修改】检查所有人是否准备好 ======
    public void CheckAllReady()
    {
        // 如果房间里根本没人，直接不管
        if (activePlayers.Count == 0) return;

        // PillowFight supports a keyboard player and a gamepad player.
        // Require two joined players before allowing the match to start.
        if (activePlayers.Count < 2)
        {
            Debug.Log("至少需要 2 名玩家才能开始游戏。");
            return;
        }

        bool isEveryoneReady = true;

        // 挨个点名，看有没有人没准备
        foreach (LobbyPlayer player in activePlayers)
        {
            if (player.isReady == false)
            {
                // 只要发现有一个人没准备，就判定为 false
                isEveryoneReady = false;
                break; // 不用往下查了
            }
        }

        // 如果所有人都准备了
        if (isEveryoneReady)
        {
            Debug.Log($"全部 {activePlayers.Count} 名玩家均已准备完毕！发车！");
            
            // 自动跳入正式关卡
            SceneManager.LoadScene("LevelScene"); 
        }
        else
        {
            Debug.Log("有人准备了，但还有人没准备好，继续等待...");
        }
    }
}
