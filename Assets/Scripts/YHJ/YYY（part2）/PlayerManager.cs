using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[RequireComponent(typeof(PlayerInputManager))]
public class PlayerManager : MonoBehaviour
{
    #region ��ܵ�һ��д��
    /*[Header("���Ԥ���������ɵ�")]
    public GameObject playerPrefab;          // ���Ԥ����
    public Transform[] spawnPoints;          // ���ɵ����飨�����ID�������� spawnPoints[0] �����1��

    [Header("��������")]
    public InputActionAsset inputActions;    // PlayerControls �ʲ�������Ϊ��������� PlayerInput �����

    private PlayerInputManager inputManager;
    public Dictionary<int, GameObject> players = new Dictionary<int, GameObject>(); // ���ID -> ��Ҷ���

    public static PlayerManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        inputManager = GetComponent<PlayerInputManager>();
        if (inputManager != null)
        {
            inputManager.onPlayerJoined += OnPlayerJoined;
            inputManager.onPlayerLeft += OnPlayerLeft;
            // ��Ҫ����Ϊ����Ҫ�Լ�ʵ�������Ԥ���壬���Բ�Ҫ���� inputManager.playerPrefab
        }
        else
        {
            Debug.LogError("��Ҫ PlayerInputManager �����");
        }
    }

    private void OnPlayerJoined(PlayerInput playerInput)
    {
        int deviceId = playerInput.playerIndex;   // �豸������0,1,2...��
        int playerId = GetNextAvailablePlayerId();
        if (playerId == -1)
        {
            Debug.LogWarning("����Ѵ����ޣ��޷�����");
            // ����Ĭ�����ɵ� PlayerInput ���壨��Ϊû������ playerPrefab������һ�������壩
            Destroy(playerInput.gameObject);
            return;
        }

        // ȷ������λ��
        Vector3 spawnPos = (spawnPoints != null && spawnPoints.Length >= playerId)
            ? spawnPoints[playerId - 1].position
            : Vector3.zero;

        // ʵ�������
        GameObject newPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        // ���� PlayerInput ���������
        var newPlayerInput = newPlayer.AddComponent<PlayerInput>();
        newPlayerInput.actions = inputActions;
        newPlayerInput.defaultControlScheme = playerInput.defaultControlScheme; // �Զ�ʶ���ֱ�/����
        newPlayerInput.notificationBehavior = PlayerNotifications.SendMessages; // ��Ԥ��������һ��

        // ��ʼ����ҿ�����
        PlayerController controller = newPlayer.GetComponent<PlayerController>();
        //if (controller != null) controller.Initialize(playerId);

        // �洢ӳ��
        players[playerId] = newPlayer;

        // ����Ĭ�����ɵ� PlayerInput ���壨���Ѿ����ʹ����
        Destroy(playerInput.gameObject);
    }

    private void OnPlayerLeft(PlayerInput playerInput)
    {
        // Ѱ�Ҹ��豸��Ӧ����ң���������û�б����豸����ҵ�ֱ��ӳ�䣬����ͨ��������� PlayerInput ���ã�
        int? foundPlayerId = null;
        foreach (var kvp in players)
        {
            var pi = kvp.Value.GetComponent<PlayerInput>();
            if (pi == playerInput)
            {
                foundPlayerId = kvp.Key;
                break;
            }
        }
        if (foundPlayerId.HasValue)
        {
            Destroy(players[foundPlayerId.Value]);
            players.Remove(foundPlayerId.Value);
        }

        if (players.Count == 0)
        {
            // ��������뿪�����Է������˵���������Ϸ
            Debug.Log("����������뿪������ѡ�˽���");
        }
    }

    private int GetNextAvailablePlayerId()
    {
        for (int i = 1; i <= 4; i++) // ���֧��4�����
        {
            if (!players.ContainsKey(i))
                return i;
        }
        return -1;
    }*/
    #endregion
    #region AI��һ��ĵ�
    /*[Header("���Ԥ���������ɵ�")]
    public GameObject playerPrefab;          // ���Ԥ����
    public Transform[] spawnPoints;          // ���ɵ����飨�����ID�������� spawnPoints[0] �����1��

    [Header("��������")]
    public InputActionAsset inputActions;    // PlayerControls �ʲ�������Ϊ��������� PlayerInput �����

    private PlayerInputManager inputManager;
    public Dictionary<int, GameObject> players = new Dictionary<int, GameObject>(); // ���ID -> ��Ҷ���

    public static PlayerManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        inputManager = GetComponent<PlayerInputManager>();
        if (inputManager != null)
        {
            inputManager.onPlayerJoined += OnPlayerJoined;
            inputManager.onPlayerLeft += OnPlayerLeft;
            // ��Ҫ����Ϊ����Ҫ�Լ�ʵ�������Ԥ���壬���Բ�Ҫ���� inputManager.playerPrefab
            inputManager.playerPrefab = null; // �޸���ǿ�ƹر��Զ�����
        }
        else
        {
            Debug.LogError("��Ҫ PlayerInputManager �����");
        }
    }

    private void OnPlayerJoined(PlayerInput playerInput)
    {
        // ������ϵͳ�Զ����ɵĿ�����
        Destroy(playerInput.gameObject);

        int playerId = GetNextAvailablePlayerId();
        if (playerId == -1)
        {
            Debug.LogWarning("����Ѵ����ޣ��޷�����");
            return;
        }

        // ȷ������λ��
        Vector3 spawnPos = (spawnPoints != null && spawnPoints.Length >= playerId)
            ? spawnPoints[playerId - 1].position
            : Vector3.zero;

        // ʵ�������
        GameObject newPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        // ���� PlayerInput ���������
        var newPlayerInput = newPlayer.GetComponent<PlayerInput>();
        if (newPlayerInput == null)
            newPlayerInput = newPlayer.AddComponent<PlayerInput>();

        newPlayerInput.actions = inputActions;
        newPlayerInput.defaultControlScheme = playerInput.defaultControlScheme;
        newPlayerInput.notificationBehavior = PlayerNotifications.SendMessages;

        // �ؼ�������Ҹ�ֵ�Լ���ID
        PlayerController controller = newPlayer.GetComponent<PlayerController>();
        if (controller != null)
            controller.SetPlayerId(playerId); // �޸�����ID

        // �洢ӳ��
        players[playerId] = newPlayer;
    }

    private void OnPlayerLeft(PlayerInput playerInput)
    {
        // ƥ���豸�ҵ���Ӧ���
        int foundPlayerId = -1;
        foreach (var kvp in players)
        {
            var pi = kvp.Value.GetComponent<PlayerInput>();
            if (pi != null && pi.devices[0] == playerInput.devices[0])
            {
                foundPlayerId = kvp.Key;
                break;
            }
        }

        if (foundPlayerId != -1)
        {
            Destroy(players[foundPlayerId]);
            players.Remove(foundPlayerId);
        }

        if (players.Count == 0)
        {
            Debug.Log("����������뿪������ѡ�˽���");
        }
    }

    private int GetNextAvailablePlayerId()
    {
        for (int i = 1; i <= 4; i++) // ���֧��4�����
        {
            if (!players.ContainsKey(i))
                return i;
        }
        return -1;
    }

    /// <summary>
    /// ��ѯ�������������ֱ���ID
    /// </summary>
    public int SearchForCurrentPlayerDeviceID()
    {
        if (players.Count > 0)
            return players.Keys.GetEnumerator().Current;
        return 0;
    }*/
    #endregion
    #region AI修改第二版
    /*// =========================
    // 方案A(A1)版玩家管理器：
    // - 由 PlayerInputManager 负责实例化玩家与设备配对（InputUser pairing）
    // - 本脚本负责：出生点放置、分配 playerId、维护 players 字典
    // =========================

    [Header("玩家预制体与生成点")]
    // 玩家预制体：应包含 PlayerInput + PlayerController 等组件；由 PlayerInputManager 自动实例化
    public GameObject playerPrefab;
    // 出生点数组：按 playerId(1..4) 映射到 spawnPoints[playerId-1]
    public Transform[] spawnPoints;

    // PlayerInputManager 引用：用于设置 playerPrefab、订阅加入/离开回调
    private PlayerInputManager inputManager;
    // playerId(1..4) -> player GameObject
    // 玩家字典：用于按玩家ID找到对应对象（EventManager 会用它做对象一致性校验）
    public Dictionary<int, GameObject> players = new Dictionary<int, GameObject>();

    // 单例：方便全局访问 PlayerManager.instance / players
    public static PlayerManager instance;

    /// <summary>
    /// 单例初始化与去重；保留跨场景对象。
    /// </summary>
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 初始化 PlayerInputManager：指定玩家预制体，并订阅加入/离开事件。
    /// </summary>
    private void Start()
    {
        inputManager = GetComponent<PlayerInputManager>();
        // A1：让 PlayerInputManager 自动实例化并负责配对设备
        inputManager.playerPrefab = playerPrefab;
        inputManager.onPlayerJoined += OnPlayerJoined;
        inputManager.onPlayerLeft += OnPlayerLeft;
    }

    /// <summary>
    /// 新玩家加入回调：playerInput 为系统创建的该玩家对象上的 PlayerInput。
    /// 这里用 playerIndex 作为稳定“加入顺序”，转换成 playerId(1..4)，并设置出生点与控制器ID。
    /// </summary>
    private void OnPlayerJoined(PlayerInput playerInput)
    {
        // 用系统给的 playerIndex 作为稳定的“加入顺序”
        // 显示层想要 1..4 就 +1
        int playerId = playerInput.playerIndex + 1;
        if (playerId < 1 || playerId > 4)
        {
            Debug.LogWarning($"玩家超过上限: {playerId}，将移除该玩家对象。");
            Destroy(playerInput.gameObject);
            return;
        }
        // 放到生成点
        if (spawnPoints != null && spawnPoints.Length >= playerId && spawnPoints[playerId - 1] != null)
        {
            playerInput.transform.position = spawnPoints[playerId - 1].position;
            playerInput.transform.rotation = spawnPoints[playerId - 1].rotation;
        }
        else
        {
            playerInput.transform.position = Vector3.zero;
        }
        // 绑定玩家ID给控制器
        var controller = playerInput.GetComponent<PlayerController>();
        if (controller != null)
            controller.SetPlayerId(playerId);
        players[playerId] = playerInput.gameObject;
        // 关键点说明：
        // 设备隔离不在这里做，而是依赖 PlayerInputManager + Control Scheme + InputUser pairing 自动完成
        // 前提：InputActions 中必须有 Gamepad 等 Control Scheme，并正确配置 Joining Behavior
    }

    /// <summary>
    /// 玩家离开回调：按 playerIndex 推回 playerId，并从 players 字典移除。
    /// </summary>
    private void OnPlayerLeft(PlayerInput playerInput)
    {
        int playerId = playerInput.playerIndex + 1;
        if (players.TryGetValue(playerId, out var go) && go == playerInput.gameObject)
        {
            players.Remove(playerId);
        }
        if (players.Count == 0)
        {
            Debug.Log("所有玩家已离开，返回选人界面");
        }
    }*/
    #endregion
    #region 陈傲天修改第一版

    //要是不在这两个场景，Awake里就退出
    [Header("选人场景和游戏场景的名字")]
    //选人场景的名字
    public string selectSceneName = null;
    //游戏场景的名字
    public string levelSceneName = null;

    //手动写入四个玩家的生成位置
    public Vector3[] playerPos=new Vector3[4];
    
    //人物外形的列表，需要拖入所有人物外形预制体
    [Header("游戏场景 - 人物外形Prefab列表（Inspector 直接拖入所有不同外形Prefab）")]
    [Tooltip("不同名字，但脚本结构完全相同")]
    public List<GameObject> characterPrefabs = new List<GameObject>();
        
    // 单例
    public static PlayerManager instance;
    
    private void Awake()
    {
        if (SceneManager.GetActiveScene().name != levelSceneName &&
            SceneManager.GetActiveScene().name != selectSceneName)
        {
            return;//不是选人场景和游戏场景，脚本直接退出
        }
        
        //单例模式
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    #endregion
    #region AI修改第三版

    /*[Header("选人场景 - 空壳Prefab（只挂 PlayerInput + 选择脚本）")]
    [Tooltip("推荐创建一个极简 PlayerSlot Prefab，只挂 PlayerInput 和你的选择脚本")]
    public GameObject playerSlotPrefab;

    [Header("游戏场景 - 人物外形Prefab列表（Inspector 直接拖入所有不同外形Prefab）")]
    [Tooltip("不同名字，但脚本结构完全相同")]
    public List<GameObject> characterPrefabs = new List<GameObject>();

    [Header("游戏出生点（LevelScene 使用，按 playerId-1 索引）")]
    public Transform[] spawnPoints;

    // PlayerInputManager 引用
    private PlayerInputManager inputManager;

    // 记录：playerId → 选中的人物Prefab（未实例化，仅记录）
    public Dictionary<int, GameObject> selectedPrefabs = new Dictionary<int, GameObject>();

    // 记录：playerId → 加入时的设备（用于 LevelScene 绑定手柄）
    private Dictionary<int, InputDevice> playerDevices = new Dictionary<int, InputDevice>();

    // 记录：playerId → 是否已确认选择（确认后不可修改）
    private Dictionary<int, bool> playerReady = new Dictionary<int, bool>();

    // 游戏中实际实例化的玩家对象（LevelScene 使用）
    public Dictionary<int, GameObject> players = new Dictionary<int, GameObject>();

    // 单例
    public static PlayerManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // 订阅场景切换（进入 LevelScene 时自动生成玩家）
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        inputManager = GetComponent<PlayerInputManager>();
        
        // 设置空壳 Prefab（PlayerSelect 场景使用）
        if (playerSlotPrefab != null)
            inputManager.playerPrefab = playerSlotPrefab;

        inputManager.onPlayerJoined += OnPlayerJoined;
        inputManager.onPlayerLeft += OnPlayerLeft;

        Debug.Log("PlayerManager 初始化完成（已适配两场景需求）");
    }

    private void OnDestroy()
    {
        if (inputManager != null)
        {
            inputManager.onPlayerJoined -= OnPlayerJoined;
            inputManager.onPlayerLeft -= OnPlayerLeft;
        }
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// 新玩家加入（仅在 PlayerSelect 场景触发）
    /// 只记录 ID、设备、初始化 ready 状态，不生成人物、不使用 spawnPoints
    /// </summary>
    private void OnPlayerJoined(PlayerInput playerInput)
    {
        int playerId = playerInput.playerIndex + 1;
        if (playerId < 1 || playerId > 4)
        {
            Debug.LogWarning($"玩家超过上限: {playerId}，已移除");
            Destroy(playerInput.gameObject);
            return;
        }

        // 记录设备（用于 LevelScene 绑定手柄）
        if (playerInput.devices.Count > 0)
            playerDevices[playerId] = playerInput.devices[0];

        // 初始化确认状态
        playerReady[playerId] = false;

        // 临时记录空壳对象（可选，用于 Select 场景管理）
        players[playerId] = playerInput.gameObject;

        Debug.Log($"✅ 玩家 {playerId} 加入（设备: {playerDevices[playerId]?.name}） - 等待选择人物");
    }

    /// <summary>
    /// 玩家离开（断联）
    /// </summary>
    private void OnPlayerLeft(PlayerInput playerInput)
    {
        int playerId = playerInput.playerIndex + 1;

        playerDevices.Remove(playerId);
        selectedPrefabs.Remove(playerId);
        playerReady.Remove(playerId);

        if (players.TryGetValue(playerId, out var go) && go == playerInput.gameObject)
            players.Remove(playerId);

        Debug.Log($"❌ 玩家 {playerId} 离开（仅销毁对应对象）");
    }

    /// <summary>
    /// 【由你的 PlayerSelector 脚本调用】设置选中人物外形
    /// </summary>
    public void SetSelectedCharacter(int playerId, GameObject characterPrefab)
    {
        if (playerId < 1 || playerId > 4 || characterPrefab == null) return;

        selectedPrefabs[playerId] = characterPrefab;
        Debug.Log($"玩家 {playerId} 选中外形: {characterPrefab.name}");
    }

    /// <summary>
    /// 【由你的 PlayerSelector 脚本调用】确认选择（L1 键）
    /// 确认后不可修改
    /// </summary>
    public void ConfirmSelection(int playerId)
    {
        if (!playerReady.ContainsKey(playerId)) return;

        playerReady[playerId] = true;
        Debug.Log($"玩家 {playerId} 已确认选择（锁定）");

        if (AllPlayersReady())
        {
            Debug.Log("🎉 所有玩家已确认，可进入 LevelScene");
            // 你可以在 UI 里加一个“全部 Ready”提示，或在这里自动加载场景：
            // SceneManager.LoadScene("LevelScene");
        }
    }

    /// <summary>
    /// 检查是否所有玩家都已确认
    /// </summary>
    public bool AllPlayersReady()
    {
        if (playerReady.Count == 0) return false;
        foreach (var ready in playerReady.Values)
        {
            if (!ready) return false;
        }
        return true;
    }

    /// <summary>
    /// 场景加载回调：进入 LevelScene 时自动生成所有玩家
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "LevelScene") // ← 请把你的实际游戏场景名称改成一致
        {
            SpawnPlayers();
        }
    }

    /// <summary>
    /// 在 LevelScene 生成所有玩家 + 绑定手柄（核心逻辑）
    /// </summary>
    public void SpawnPlayers()
    {
        // 清空旧对象
        foreach (var go in players.Values)
        {
            if (go != null) Destroy(go);
        }
        players.Clear();

        foreach (var kvp in selectedPrefabs)
        {
            int playerId = kvp.Key;
            GameObject charPrefab = kvp.Value;

            if (charPrefab == null) continue;

            // 固定出生点
            Vector3 pos = Vector3.zero;
            Quaternion rot = Quaternion.identity;
            if (spawnPoints != null && spawnPoints.Length >= playerId && spawnPoints[playerId - 1] != null)
            {
                pos = spawnPoints[playerId - 1].position;
                rot = spawnPoints[playerId - 1].rotation;
            }

            GameObject playerGO = Instantiate(charPrefab, pos, rot);

            // 关键：绑定对应手柄设备（保证每个手柄只能控制自己的玩家）
            PlayerInput playerInputComp = playerGO.GetComponent<PlayerInput>();
            if (playerInputComp != null && playerDevices.TryGetValue(playerId, out InputDevice device) && device != null && device.added)
            {
                playerInputComp.user.AssociateWithDevice(device);
                playerInputComp.ActivateInput();
                // 如果你的 Input Action Asset 有 Control Scheme "Gamepad"，可加上：
                // playerInputComp.SwitchCurrentControlScheme("Gamepad", device);
            }
            else if (playerInputComp == null)
            {
                Debug.LogWarning($"警告：人物Prefab {charPrefab.name} 缺少 PlayerInput 组件！手柄无法绑定。");
            }

            // 设置玩家ID到你的控制器脚本
            var controller = playerGO.GetComponent<PlayerController>();
            if (controller != null)
                controller.SetPlayerId(playerId);

            players[playerId] = playerGO;

            Debug.Log($"✅ 玩家 {playerId} 生成 {charPrefab.name} 并绑定手柄");
        }
    }*/

    #endregion
}