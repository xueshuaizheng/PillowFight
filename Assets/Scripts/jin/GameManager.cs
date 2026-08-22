
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    void Awake()
    {
        // --- 单例模式与跨场景不销毁 ---
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- 全局场景跳转（供主菜单等跨关卡逻辑调用） ---
    public void LoadStoryScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StoryScene");
    }

    public void LoadLevelScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelScene");
    }

      public void LoadLobbyScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LobbyScene");
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    public void LoadEndScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("EndScene");
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // ------------------------------------------------
    // 未来你可以把这些“需要带到下一关”的全局数据写在这里：
    // public int totalScore;      // 玩家跨关卡累计得分
    // public float masterVolume;  // 游戏的全局音量设置
    // public bool hasKey;         // 是否拿到了通关钥匙
    // ------------------------------------------------
}