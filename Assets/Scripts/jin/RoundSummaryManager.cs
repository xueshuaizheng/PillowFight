using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RoundSummaryManager : MonoBehaviour
{
    [Header("清算界面配置")]
    public float displayTime = 4f; // 在这个界面停留几秒钟？
    public string nextLevelName = "LevelScene"; // 你战斗场景的名字，填对就行

    void Start()
    {
        // 1. 呼叫记分板，让它把分数写到你刚刚创建的 "ScoreText" 文本上
        if (Score.instance != null)
        {
            Score.instance.ShowScore();
        }

        // 2. 开启协程，开始读秒倒计时
        StartCoroutine(WaitAndLoadNextRound());
    }

    private IEnumerator WaitAndLoadNextRound()
    {
        // 挂机等待指定的时间（比如 4 秒）
        yield return new WaitForSeconds(displayTime);

        // 时间到了，自动跳转回战斗场景，开始下一轮！
        Debug.Log("休息结束，正在加载下一轮...");
        SceneManager.LoadScene(nextLevelName);
    }
}