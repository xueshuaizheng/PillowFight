using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI 面板引用")]
    [Tooltip("请把你的暂停面板拖到这里")]
    public GameObject pausePanel; 

    void Start()
    {
        // 确保场景刚加载时，面板是隐藏的，时间是流动的
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        Time.timeScale = 1f; 
    }

    // 1. 触发暂停（绑定给游戏界面上的“暂停”按钮）
    public void PauseGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true); // 显示面板
            Time.timeScale = 0f;        // 冻结时间
        }
    }

    // 2. 取消暂停（绑定给暂停面板上的“继续”按钮）
    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false); // 隐藏面板
            Time.timeScale = 1f;         // 恢复时间
        }
    }

    // 3. 重新开始当前场景（绑定给暂停面板上的“重新开始”按钮）
    public void RestartLevel()
    {
        Time.timeScale = 1f; // 切换场景前务必恢复时间，否则新场景也会卡死
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 4. 退出到主菜单（绑定给暂停面板上的“退出”按钮）
    public void QuitToMainMenu()
    {
        Time.timeScale = 1f; // 切换场景前务必恢复时间
        SceneManager.LoadScene("MainMenuScene");
    }
}