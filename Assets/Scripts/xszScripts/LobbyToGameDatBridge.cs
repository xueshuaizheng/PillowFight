using UnityEngine;

public class LobbyToGameDatBridge : MonoBehaviour
{
    private int lastPlayerCount = -1;

    void Update()
    {
        SyncLobbyPlayersToGameDat();
    }

    void SyncLobbyPlayersToGameDat()
    {
        LobbyPlayer[] lobbyPlayers = FindObjectsOfType<LobbyPlayer>();

        if (lobbyPlayers.Length == lastPlayerCount) return;

        lastPlayerCount = lobbyPlayers.Length;

        GameDat.CleanLobby();

        for (int i = 0; i < lobbyPlayers.Length; i++)
        {
            GameDat.PlayerInfo info = new GameDat.PlayerInfo();
            info.playerID = i + 1;
            //Score.instance.AddPlayer(info.playerID);
            GameDat.players.Add(info);
        }

        Debug.Log($"[LobbyToGameDatBridge] 已同步 {GameDat.players.Count} 名玩家到 GameDat");
    }
}