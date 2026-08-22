using System.Collections.Generic;

public static class GameDat
{
    public class PlayerInfo
    {
        public int playerID;
    }

    public static List<PlayerInfo> players = new List<PlayerInfo>();

    public static void CleanLobby()
    {
        players.Clear();
    }
}