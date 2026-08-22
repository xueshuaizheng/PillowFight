using System.Collections.Generic;

public static class BattleRuntimeData
{
    public class PlayerEntry
    {
        public int playerID;     // 游戏内编号：1,2,3...
        public int lobbyIndex;   // Lobby 中的顺序（调试用）
    }

    public static List<PlayerEntry> joinedPlayers = new List<PlayerEntry>();

    public static void Clear()
    {
        joinedPlayers.Clear();
    }
}