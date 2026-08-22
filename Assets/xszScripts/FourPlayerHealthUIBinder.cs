using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 放到 LevelScene。
/// 不需要改 LevelScenePlayerBootstrap 原代码。
/// 它会在玩家生成后，把 P1/P2/P3/P4 分别绑定到四份 PlayerHealthUI。
/// </summary>
[DefaultExecutionOrder(1000)]
public class FourPlayerHealthUIBinder : MonoBehaviour
{
    [Header("四份血量 UI：按 P1、P2、P3、P4 顺序拖入")]
    [SerializeField] private PlayerHealthUI[] healthUIs = new PlayerHealthUI[4];

    [Header("选项")]
    [SerializeField] private bool hideUnusedUI = true;

    private const int MaxPlayers = 4;

    private IEnumerator Start()
    {
        // 正常情况下，LevelScenePlayerBootstrap 的 Start 先执行，本脚本随后同一帧绑定。
        // 如果因为执行顺序或场景加载导致还没找到玩家，就额外重试几帧，避免空引用。
        for (int attempt = 0; attempt < 5; attempt++)
        {
            if (TryBindFourPlayerHealthUI())
            {
                yield break;
            }

            yield return null;
        }

        Debug.LogWarning("[FourPlayerHealthUIBinder] 多次尝试后仍未完成 UI 绑定，请检查 GameData.players、玩家预制体 PlayerHealth、以及四份 UI 是否配置正确。");
    }

    private bool TryBindFourPlayerHealthUI()
    {
        if (healthUIs == null || healthUIs.Length == 0)
        {
            Debug.LogWarning("[FourPlayerHealthUIBinder] healthUIs 未配置。请在 Inspector 中拖入四份 PlayerHealthUI。");
            return true;
        }

        if (GameData.players == null || GameData.players.Count == 0)
        {
            Debug.LogWarning("[FourPlayerHealthUIBinder] GameData.players 为空，无法根据大厅玩家绑定 UI。");
            HideAllUIIfNeeded();
            return true;
        }

        List<KeyValuePair<int, GameData.PlayerInfo>> orderedPlayers = GameData.players
            .OrderBy(kv => kv.Key)
            .Take(MaxPlayers)
            .ToList();

        PlayerHealth[] allHealth = FindObjectsOfType<PlayerHealth>();

        // 还没有生成玩家时，先等下一帧。
        if (allHealth == null || allHealth.Length == 0)
        {
            return false;
        }

        HideAllUIIfNeeded();

        bool allBound = true;

        for (int slot = 0; slot < orderedPlayers.Count; slot++)
        {
            if (slot >= healthUIs.Length)
            {
                Debug.LogWarning($"[FourPlayerHealthUIBinder] 当前有 {orderedPlayers.Count} 名玩家，但 healthUIs 只配置了 {healthUIs.Length} 份。");
                break;
            }

            PlayerHealthUI targetUI = healthUIs[slot];
            if (targetUI == null)
            {
                Debug.LogWarning($"[FourPlayerHealthUIBinder] 第 {slot + 1} 份 UI 没有拖入，P{slot + 1} 无法绑定。 ");
                allBound = false;
                continue;
            }

            int deviceId = orderedPlayers[slot].Key;
            PlayerHealth targetHealth = allHealth.FirstOrDefault(h => h != null && h.deviceId == deviceId);

            // LevelScenePlayerBootstrap 会先调用 InitializePlayer(deviceKey, ui)，所以这里按 deviceId 找最安全。
            if (targetHealth == null)
            {
                allBound = false;
                continue;
            }

            targetUI.gameObject.SetActive(true);

            // 重新绑定到正确的 UI。游戏刚开始时血量本来就是满的，所以不会影响正常玩法。
            targetHealth.InitializePlayer(deviceId, targetUI);

            Debug.Log($"[FourPlayerHealthUIBinder] P{slot + 1} UI 已绑定到 deviceId={deviceId}");
        }

        return allBound;
    }

    private void HideAllUIIfNeeded()
    {
        if (!hideUnusedUI || healthUIs == null) return;

        for (int i = 0; i < healthUIs.Length; i++)
        {
            if (healthUIs[i] != null)
            {
                healthUIs[i].gameObject.SetActive(false);
            }
        }
    }
}