using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyReadyStarter : MonoBehaviour
{
    [Header("场景名")]
    public string levelSceneName = "LevelScene";

    private bool hasStarted = false;

    void Update()
    {
        if (hasStarted) return;

        TryStartGame();
    }

    void TryStartGame()
    {
        LobbyPlayer[] players = FindObjectsOfType<LobbyPlayer>();

        if (players.Length < 2)
            return;

        for (int i = 0; i < players.Length; i++)
        {
            if (!players[i].isReady)
            {
                return;
            }
        }

        hasStarted = true;
        Debug.Log("[LobbyReadyStarter] 两名玩家都已准备，进入 LevelScene");
        SceneManager.LoadScene(levelSceneName);
    }
}