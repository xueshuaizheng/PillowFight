using System.Collections.Generic;
using UnityEngine.InputSystem;

public static class GameData
{
    public class PlayerInfo
    {
        public InputDevice device;
        public bool isKeyboard;
        public int deviceId;
        public int playerNumber;
        public int prefabIndex;
    }

    public static Dictionary<int, PlayerInfo> players = new Dictionary<int, PlayerInfo>();

    public static int winnerDeviceId = -1;
    public static List<int> nonWinnerDeviceIds = new List<int>();

    public static void SetFinalResult(int winnerId)
    {
        winnerDeviceId = winnerId;
        nonWinnerDeviceIds.Clear();

        foreach (int id in players.Keys)
        {
            if (id != winnerId)
            {
                nonWinnerDeviceIds.Add(id);
            }
        }
    }

    public static void CleanLobby()
    {
        players.Clear();
        winnerDeviceId = -1;
        nonWinnerDeviceIds.Clear();
    }
}
