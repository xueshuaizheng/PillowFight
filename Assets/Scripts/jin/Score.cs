using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Score : MonoBehaviour
{
    public static Score instance;
    private TextMeshProUGUI scoreText;

    public struct ScoreData
    {
        public int playerID;
        public int score;
    }

    private bool isRepeat = false;
    private List<ScoreData> scoreData = new List<ScoreData>();
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }

        DontDestroyOnLoad(this.gameObject);
        //scoreText=GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddPlayer(int playerID)
    {
        foreach (ScoreData a in scoreData)
        {
            if (a.playerID == playerID)
            {
                Debug.Log("重复玩家");
                return;
            }
        }
        ScoreData b = new ScoreData();
        b.playerID = playerID;
        b.score = 0;
        scoreData.Add(b);
    }

    public void AddScore(int playerID, int deltaScore)
    {
        for (int i = 0; i < scoreData.Count; i++)
        {
            if (scoreData[i].playerID == playerID)
            {
                // 1. 取出当前值（拷贝）
                ScoreData data = scoreData[i];
                // 2. 修改拷贝
                data.score += deltaScore;
                // 3. 再存回 List
                scoreData[i] = data;
                Debug.Log("PlayerID=" + scoreData[i].playerID.ToString() + "Score=" + scoreData[i].score.ToString());
                return;
            }
        }
    }

    public void ShowScore()
    {
        TextMeshProUGUI currentScoreText = GameObject.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();

        if (currentScoreText == null)
        {
            Debug.Log("缺少文本：在这个场景里没有找到名叫 ScoreText 的物体！");
            return;
        }

        currentScoreText.gameObject.SetActive(true);
        currentScoreText.text = "=== ROUND SUMMARY ===\n\n";

        // ================= 【与截图逻辑完美同步的新版代码】 =================
        // 1. 按照 GameData 里真正记录的 playerNumber 来排序，保证展示顺序绝对正确
        scoreData.Sort((x, y) =>
        {
            int pNumX = GameData.players.ContainsKey(x.playerID) ? GameData.players[x.playerID].playerNumber : x.playerID;
            int pNumY = GameData.players.ContainsKey(y.playerID) ? GameData.players[y.playerID].playerNumber : y.playerID;
            return pNumX.CompareTo(pNumY);
        });

        // 2. 遍历分数，直接读取 GameData 里的 playerNumber 来显示
        foreach (ScoreData a in scoreData)
        {
            // 如果在 GameData 里找到了这个玩家，就用他真正的 playerNumber；否则就退回用原来的 ID
            int actualPlayerNum = a.playerID;
            if (GameData.players.ContainsKey(a.playerID))
            {
                actualPlayerNum = GameData.players[a.playerID].playerNumber;
            }

            // 输出，例如：Player 1    Score: 2
            currentScoreText.text += $"Player {actualPlayerNum}    Score: {a.score}\n";
        }
        // ====================================================================
    }
    public int GetScore(int playerID)
    {
        foreach (ScoreData data in scoreData)
        {
            if (data.playerID == playerID)
            {
                return data.score;
            }
        }
        return 0;
    }

    public int GetHighestScore()
    {
        int highest = 0;
        foreach (ScoreData data in scoreData)
        {
            if (data.score > highest)
                highest = data.score;
        }
        return highest;
    }
}
