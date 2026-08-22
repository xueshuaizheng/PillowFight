using System.Collections;
using UnityEngine;

/// <summary>
/// 根据大厅进入人数显示/隐藏完整 PlayerHUD。
/// 例如：
/// 2人进入 → 显示 P1/P2，隐藏 P3/P4
/// 3人进入 → 显示 P1/P2/P3，隐藏 P4
/// 4人进入 → 显示全部
/// </summary>
[DefaultExecutionOrder(1200)]
public class UnusedPlayerHUDHider : MonoBehaviour
{
    [Header("四套完整 HUD 根物体：按 P1、P2、P3、P4 顺序拖入")]
    [SerializeField] private GameObject[] playerHUDRoots = new GameObject[4];

    [Header("直接从 LevelScene 测试时，GameData.players 为空是否隐藏全部 HUD")]
    [SerializeField] private bool hideAllWhenNoPlayers = false;

    private IEnumerator Start()
    {
        // 等待玩家生成和 UI 绑定完成
        yield return null;
        yield return null;

        RefreshHUDVisibleState();
    }

    public void RefreshHUDVisibleState()
    {
        if (playerHUDRoots == null || playerHUDRoots.Length == 0)
        {
            Debug.LogWarning("[UnusedPlayerHUDHider] 没有配置 PlayerHUDRoots。");
            return;
        }

        int activePlayerCount = 0;

        if (GameData.players != null)
        {
            activePlayerCount = GameData.players.Count;
        }

        activePlayerCount = Mathf.Clamp(activePlayerCount, 0, playerHUDRoots.Length);

        if (activePlayerCount == 0 && !hideAllWhenNoPlayers)
        {
            Debug.Log("[UnusedPlayerHUDHider] GameData.players 为空，可能是直接从 LevelScene 测试，所以暂不隐藏 HUD。");
            return;
        }

        for (int i = 0; i < playerHUDRoots.Length; i++)
        {
            if (playerHUDRoots[i] == null)
            {
                Debug.LogWarning($"[UnusedPlayerHUDHider] Element {i} 没有拖入对应的 PlayerHUD 根物体。");
                continue;
            }

            bool shouldShow = i < activePlayerCount;
            playerHUDRoots[i].SetActive(shouldShow);

            Debug.Log($"[UnusedPlayerHUDHider] PlayerHUD_{i + 1} => {(shouldShow ? "显示" : "隐藏")}");
        }

        Debug.Log($"[UnusedPlayerHUDHider] 当前玩家数量：{activePlayerCount}");
    }
}