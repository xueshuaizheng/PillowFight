//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class PlayerHealth : MonoBehaviour
//{
//    [Header("生命系统")]
//    public int maxHearts = 3;
//    private int currentHearts = 3;
//    private bool _isInitialized = false; //精准记录该手柄设备是否完成了联机初始化

//    [Header("状态")]
//    public int deviceId;
//    public PlayerHealthUI healthUI;

//    [Header("场景跳转配置")]
//    public string endSceneName = "EndScene";
//    public string roundSummarySceneName = "RoundSummaryScene";

//    public int winScore = 8;
//    [HideInInspector] public int lastAttackerId = -1;

//    private PlayerAnimationController animController;

//    private void Awake()
//    {
//        animController = GetComponent<PlayerAnimationController>();
//        currentHearts = maxHearts;
//    }

//    public void InitializePlayer(int id, PlayerHealthUI linkedUI)
//    {
//        this.deviceId = id;
//        this.healthUI = linkedUI;
//        currentHearts = maxHearts;
//        _isInitialized = true; // 标记多手柄接入并初始化成功
//        Score.instance.AddPlayer(deviceId);

//        if (healthUI != null) healthUI.SetHealth(currentHearts);
//    }

//    // 【修改点】：增加可选参数 bool isFireDamage，默认为 false 区分伤害源
//    public void TakeDamage(int damage, bool isFireDamage = false)
//    {
//        // 安全锁1：如果已经死了，不允许再次扣血和触发 Die()
//        if (currentHearts <= 0 && _isInitialized) return;

//        // 安全锁2：如果未经过联机分配就提前踩火，强制先同步满血并激活状态锁，防止数值默认0引发秒死
//        if (!_isInitialized)
//        {
//            currentHearts = maxHearts;
//            _isInitialized = true;
//            Debug.LogWarning($"[生命系统] 玩家 {gameObject.name} 尚未联机初始化就被环境击中，已强制激活生命状态。");
//        }

//        currentHearts = Mathf.Max(0, currentHearts - damage);
//        Debug.Log($"设备 {deviceId} 受到伤害！是否为火焰伤害: {isFireDamage}，剩余血量：{currentHearts}");

//        if (healthUI != null) healthUI.SetHealth(currentHearts);

//        // ==================【核心修改：根据伤害源播放对应的动画】==================
//        if (animController != null)
//        {
//            if (isFireDamage)
//            {
//                animController.PlayFireHitAnimation(); // 播放踩火/灼烧受击动作
//            }
//            else
//            {
//                animController.PlayHitAnimation();     // 播放普通受击动作（枕头砸中）
//            }
//        }
//        // =========================================================================

//        if (currentHearts == 0)
//        {
//            Die();
//        }
//    }

//    private void Die()
//    {
//        int killerId = this.lastAttackerId;
//        Debug.Log($"玩家 {deviceId} 阵亡，杀手是 {killerId}。开始本轮加分结算！");

//        if (Score.instance != null)
//        {
//            foreach (int id in GameData.players.Keys)
//            {
//                if (id == this.deviceId) continue;
//                else if (id == killerId)
//                {
//                    Score.instance.AddScore(id, 2);
//                    Debug.Log($"[结算] 凶手 {id} 加 2 分！");
//                }
//                else
//                {
//                    Score.instance.AddScore(id, 1);
//                    Debug.Log($"[结算] 幸存者 {id} 加 1 分！");
//                }
//            }

//            int finalWinnerId = -1;
//            foreach (int id in GameData.players.Keys)
//            {
//                if (Score.instance.GetScore(id) >= winScore)
//                {
//                    finalWinnerId = id;
//                    break;
//                }
//            }

//            if (finalWinnerId != -1)
//            {
//                GameData.SetFinalResult(finalWinnerId);
//                SceneManager.LoadScene(endSceneName);
//            }
//            else
//            {
//                SceneManager.LoadScene(roundSummarySceneName);
//            }
//        }
//    }
//}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // 引入 Input System
using System.Collections;      // 引入协程支持

public class PlayerHealth : MonoBehaviour
{
    [Header("生命系统")]
    public int maxHearts = 3;
    private int currentHearts = 3;
    private bool _isInitialized = false; // 精准记录该手柄设备是否完成了联机初始化

    [Header("状态")]
    public int deviceId;
    public PlayerHealthUI healthUI;

    [Header("场景跳转配置")]
    public string endSceneName = "EndScene";
    public string roundSummarySceneName = "RoundSummaryScene";

    public int winScore = 8;
    [HideInInspector] public int lastAttackerId = -1;

    private PlayerAnimationController animController;

    private void Awake()
    {
        animController = GetComponent<PlayerAnimationController>();
        currentHearts = maxHearts;
    }

    public void InitializePlayer(int id, PlayerHealthUI linkedUI)
    {
        this.deviceId = id;
        this.healthUI = linkedUI;
        currentHearts = maxHearts;
        _isInitialized = true; // 标记多手柄接入并初始化成功
        Score.instance.AddPlayer(deviceId);

        if (healthUI != null) healthUI.SetHealth(currentHearts);
    }

    // 增加可选参数 bool isFireDamage，默认为 false 区分伤害源
    public void TakeDamage(int damage, bool isFireDamage = false)
    {
        // 安全锁1：如果已经死了，不允许再次扣血和触发 Die()
        if (currentHearts <= 0 && _isInitialized) return;

        // 安全锁2：如果未经过联机分配就提前踩火，强制先同步满血并激活状态锁，防止数值默认0引发秒死
        if (!_isInitialized)
        {
            currentHearts = maxHearts;
            _isInitialized = true;
            Debug.LogWarning($"[生命系统] 玩家 {gameObject.name} 尚未联机初始化就被环境击中，已强制激活生命状态。");
        }

        currentHearts = Mathf.Max(0, currentHearts - damage);
        Debug.Log($"设备 {deviceId} 受到伤害！是否为火焰伤害: {isFireDamage}，剩余血量：{currentHearts}");

        if (healthUI != null) healthUI.SetHealth(currentHearts);

        // ==================【动画与手柄震动反馈】==================
        if (animController != null)
        {
            if (isFireDamage)
            {
                animController.PlayFireHitAnimation();
                // 火焰伤害：高频轻微震动较长，模拟灼烧感
                TriggerVibration(0.1f, 0.4f, 0.5f);
            }
            else
            {
                animController.PlayHitAnimation();
                // 物理砸中：低频强烈震动短促，模拟重击感
                TriggerVibration(0.8f, 0.2f, 0.15f);
            }
        }
        // ==========================================================

        if (currentHearts == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        int killerId = this.lastAttackerId;
        Debug.Log($"玩家 {deviceId} 阵亡，杀手是 {killerId}。开始本轮加分结算！");

        if (Score.instance != null)
        {
            foreach (int id in GameData.players.Keys)
            {
                if (id == this.deviceId) continue;
                else if (id == killerId)
                {
                    Score.instance.AddScore(id, 2);
                    Debug.Log($"[结算] 凶手 {id} 加 2 分！");
                }
                else
                {
                    Score.instance.AddScore(id, 1);
                    Debug.Log($"[结算] 幸存者 {id} 加 1 分！");
                }
            }

            int finalWinnerId = -1;
            foreach (int id in GameData.players.Keys)
            {
                if (Score.instance.GetScore(id) >= winScore)
                {
                    finalWinnerId = id;
                    break;
                }
            }

            if (finalWinnerId != -1)
            {
                GameData.SetFinalResult(finalWinnerId);
                SceneManager.LoadScene(endSceneName);
            }
            else
            {
                SceneManager.LoadScene(roundSummarySceneName);
            }
        }
    }

    // ==================【手柄震动底层逻辑】==================
    private void TriggerVibration(float lowFrequency, float highFrequency, float duration)
    {
        Gamepad gamepad = GetGamepadByDeviceId();
        if (gamepad != null)
        {
            StartCoroutine(VibrationRoutine(gamepad, lowFrequency, highFrequency, duration));
        }
    }

    private IEnumerator VibrationRoutine(Gamepad gamepad, float lowFrequency, float highFrequency, float duration)
    {
        // 开启震动：参数范围 0.0f 到 1.0f
        gamepad.SetMotorSpeeds(lowFrequency, highFrequency);

        // 等待指定的时间
        yield return new WaitForSeconds(duration);

        // 停止震动（必须手动停止，否则电机将一直运行）
        if (gamepad != null)
        {
            gamepad.SetMotorSpeeds(0f, 0f);
        }
    }

    private Gamepad GetGamepadByDeviceId()
    {
        // 遍历所有已连接的手柄，匹配与当前玩家绑定的 deviceId
        foreach (var pad in Gamepad.all)
        {
            if (pad.deviceId == this.deviceId)
            {
                return pad;
            }
        }
        return null;
    }
    // ========================================================
}