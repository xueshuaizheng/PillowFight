using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

public class LevelScenePlayerBootstrap : MonoBehaviour
{
    [Header("与大厅角色选择顺序一致（索引 = prefabIndex）")]
    [SerializeField] private GameObject[] characterPrefabs;

    [Header("出生点（按本局玩家序号 0..N-1）")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("UI 引用 (请将场景中的UI节点拖入)")]
    public PlayerHealthUI player1HealthUI; // 1P血条UI (对应 TopLeftHealthRoot)
    public PlayerHealthUI player2HealthUI; // 2P血条UI (对应 TopRightHealthRoot)

    [Header("局内输入（与角色预制体上 PlayerInput 使用同一资产）")]
    [SerializeField] private InputActionAsset gameplayInputActions;

    [Tooltip("默认启用的 Action Map 名，例如 Player1")]
    [SerializeField] private string defaultActionMapName = "Player1";

    private void Start()
    {
        if (GameData.players == null || GameData.players.Count == 0)
        {
            Debug.LogWarning("LevelScenePlayerBootstrap: GameData.players 为空，跳过生成。");
            return;
        }

        // Keep the same player ordering chosen in the lobby.
        var ordered = GameData.players.OrderBy(kv => kv.Value.playerNumber).ToList();
        int slot = 0;

        foreach (var kv in ordered)
        {
            int deviceKey = kv.Key; // 核心：设备物理ID
            GameData.PlayerInfo info = kv.Value;

            if (characterPrefabs == null || info.prefabIndex < 0 || info.prefabIndex >= characterPrefabs.Length) continue;
            GameObject prefab = characterPrefabs[info.prefabIndex];
            if (prefab == null) continue;

            Vector3 pos = spawnPoints != null && slot < spawnPoints.Length ? spawnPoints[slot].position : Vector3.zero;
            Quaternion rot = spawnPoints != null && slot < spawnPoints.Length ? spawnPoints[slot].rotation : Quaternion.identity;

            // 1. 实例化角色
            GameObject instance = Instantiate(prefab, pos, rot);
            int playerSlotId = slot + 1; // 仅作为 UI 排位序号

            // 2. PlayerInput 绑定与设置
            PlayerInput pi = instance.GetComponent<PlayerInput>();
            if (pi == null) pi = instance.AddComponent<PlayerInput>();

            // ==================【终极杀招：克隆独立大脑】==================
            if (gameplayInputActions != null)
            {
                pi.actions = Instantiate(gameplayInputActions);
                if (!string.IsNullOrEmpty(defaultActionMapName))
                    pi.defaultActionMap = defaultActionMapName;
            }

            // ==================【硬件绝对隔离】==================
            pi.neverAutoSwitchControlSchemes = true;

            if (info.device != null && info.device.added)
            {
                if (pi.user.valid) pi.user.UnpairDevices();
                InputUser.PerformPairingWithDevice(info.device, user: pi.user);

                // Keyboard and mouse form one local-player profile. Joining is
                // initiated by the keyboard, so pair the mouse explicitly too.
                if (info.isKeyboard && Mouse.current != null && Mouse.current.added)
                {
                    InputUser.PerformPairingWithDevice(Mouse.current, user: pi.user);
                }

                pi.ActivateInput();
            }

            // 3. 注入 PlayerController
            PlayerController ctrl = instance.GetComponent<PlayerController>();
            if (ctrl != null)
            {
                ctrl.BindFromLobbyData(playerSlotId, deviceKey, info.isKeyboard);
                ctrl.InitializeInputBindings(); 
            }

            // 4. 将物理设备 ID (deviceKey) 同步注入所有分管逻辑的组件
            var move = instance.GetComponentInChildren<PlayerMove>();
            if (move != null) move.SetDeviceId(deviceKey); 

            var pick = instance.GetComponentInChildren<PlayerPickUpOnly>();
            if (pick != null) pick.deviceId = deviceKey;

            var arc = instance.GetComponentInChildren<ArcAimThrow>();
            if (arc != null) arc.deviceId = deviceKey;
            
            // ==================【新增：生命与 UI 动态绑定】==================
            var health = instance.GetComponentInChildren<PlayerHealth>();
            if (health != null) 
            {
                // 根据排位分配对应的UI。0号位给 player1UI，1号位给 player2UI
                PlayerHealthUI targetUI = (slot == 0) ? player1HealthUI : player2HealthUI;
                
                // InitializePlayer 包含了设置 deviceId 和 healthUI，以及当前血量满血并刷新 UI
                health.InitializePlayer(deviceKey, targetUI);
            }
            // =========================================================

            instance.name = $"Player_Device{deviceKey}_Prefab_{info.prefabIndex}";
            slot++;
        }
    }
}
