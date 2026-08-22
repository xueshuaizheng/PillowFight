using UnityEngine;

public class LobbyPlayerSyncBridge : MonoBehaviour
{
    private int lastPlayerCount = -1;

    void Update()
    {
        SyncPlayers();
    }

    void SyncPlayers()
    {
        LobbyPlayer[] lobbyPlayers = FindObjectsOfType<LobbyPlayer>();

        if (lobbyPlayers.Length == lastPlayerCount) return;

        lastPlayerCount = lobbyPlayers.Length;

        BattleRuntimeData.Clear();

        for (int i = 0; i < lobbyPlayers.Length; i++)
        {
            BattleRuntimeData.PlayerEntry entry = new BattleRuntimeData.PlayerEntry();
            entry.playerID = i + 1;   // P1, P2...
            entry.lobbyIndex = i;

            BattleRuntimeData.joinedPlayers.Add(entry);
        }

        Debug.Log($"[LobbyPlayerSyncBridge] 已同步 {BattleRuntimeData.joinedPlayers.Count} 名玩家");
    }
}