// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;
// using System.Collections;

// public class AVGCutsceneController : MonoBehaviour
// {
//     [Header("UI 引用")]
//     public Image backgroundImage;
//     public GameObject textBoxPanel; 
//     public TMP_Text dialogueText;    
//     public Button nextButton;        

//     [Header("图片资源")]
//     public Sprite cutscene1; 
//     public Sprite cutscene2; 
//     public Sprite cutscene3; 
//     public Sprite cutscene4; 
//     public Sprite cutscene5; // ✨ 新增：第五张图

//     [Header("对话内容设置")]
//     [TextArea(2, 3)]
//     public string[] scene1Dialogues; 
//     [TextArea(2, 3)]
//     public string[] scene4Dialogues; 
//     [TextArea(2, 3)]
//     public string[] scene5Dialogues; // ✨ 新增：第五张图的台词

//     // === 内部状态变量 ===
//     // 0: 图1文本
//     // 1: 2、3图动画
//     // 2: 图4文本
//     // 3: 图5文本 (✨ 新增状态)
//     private int currentState = 0; 
//     private int currentDialogueIndex = 0; 
//     private Coroutine animCoroutine;      

//     void Start()
//     {
//         // 我们已经在面板里绑定了，所以这里不再用代码绑定，防止双重触发！
//         StartScene1();
//     }

//     void StartScene1()
//     {
//         currentState = 0;
//         currentDialogueIndex = 0;
//         backgroundImage.sprite = cutscene1;
        
//         textBoxPanel.SetActive(true);
//         if (scene1Dialogues.Length > 0)
//             dialogueText.text = scene1Dialogues[0];
//     }

//     public void OnNextButtonClicked()
//     {
//         if (currentState == 0) // 【图1文本阶段】
//         {
//             currentDialogueIndex++; 

//             if (currentDialogueIndex < scene1Dialogues.Length)
//             {
//                 dialogueText.text = scene1Dialogues[currentDialogueIndex];
//             }
//             else
//             {
//                 currentState = 1;
//                 textBoxPanel.SetActive(false); 
//                 dialogueText.text = ""; 
//                 animCoroutine = StartCoroutine(PlayAnimation());
//             }
//         }
//         else if (currentState == 1) // 【图2、图3动画阶段】
//         {
//             if (animCoroutine != null) StopCoroutine(animCoroutine);
            
//             currentState = 2;
//             currentDialogueIndex = 0;
//             backgroundImage.sprite = cutscene4;
//             textBoxPanel.SetActive(true);
            
//             if (scene4Dialogues.Length > 0)
//                 dialogueText.text = scene4Dialogues[0];
//         }
//        else if (currentState == 2) // 【图4文本阶段】
//         {
//             currentDialogueIndex++;

//             if (currentDialogueIndex < scene4Dialogues.Length)
//             {
//                 dialogueText.text = scene4Dialogues[currentDialogueIndex];
//             }
//             else
//             {
//                 // ✨ 关键修改：图4没字了，切到图5，并隐藏所有UI
//                 currentState = 3;
//                 backgroundImage.sprite = cutscene5; // 切到图5
                
//                 textBoxPanel.SetActive(false);      // 隐藏对话框底板
//                 nextButton.gameObject.SetActive(false); // ✨ 新增：隐藏右下角的手柄按钮
//             }
//         }
//         else if (currentState == 3) // 【图5展示阶段（无UI纯净版）】
//         {
//             // 在纯净图5状态下再次点击（如果需要的话，通常可以用全屏隐形按钮触发，或者加个计时器自动跳转）
//             Debug.Log("过场动画结束！准备进入下一个场景！");
//         }
//     }
//     IEnumerator PlayAnimation()
//     {
//         while (true)
//         {
//             backgroundImage.sprite = cutscene2;
//             yield return new WaitForSeconds(0.5f);
            
//             backgroundImage.sprite = cutscene3;
//             yield return new WaitForSeconds(0.5f);
//         }
//     }
// }
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AVGCutsceneController : MonoBehaviour
{
    [Header("UI 引用")]
    public Image backgroundImage;
    public GameObject textBoxPanel; 
    public TMP_Text dialogueText;    
    public Button nextButton;        // 右下角的继续对话小按钮
    public GameObject jumpSceneButton; // ✨ 新增：右上角用来跳关的枕头Next按钮

    [Header("图片资源")]
    public Sprite cutscene1; 
    public Sprite cutscene2; 
    public Sprite cutscene3; 
    public Sprite cutscene4; 
    public Sprite cutscene5; 

    [Header("对话内容设置")]
    [TextArea(2, 3)]
    public string[] scene1Dialogues; 
    [TextArea(2, 3)]
    public string[] scene4Dialogues; 
    [TextArea(2, 3)]
    public string[] scene5Dialogues; 

    private int currentState = 0; 
    private int currentDialogueIndex = 0; 
    private Coroutine animCoroutine;      

    void Start()
    {
        StartScene1();
    }

    void StartScene1()
    {
        currentState = 0;
        currentDialogueIndex = 0;
        backgroundImage.sprite = cutscene1;
        
        textBoxPanel.SetActive(true);
        // ✨ 一开始隐藏右上角的跳关按钮
        if (jumpSceneButton != null) jumpSceneButton.SetActive(false); 

        if (scene1Dialogues.Length > 0)
            dialogueText.text = scene1Dialogues[0];
    }

    public void OnNextButtonClicked()
    {
        if (currentState == 0) // 【图1】
        {
            currentDialogueIndex++; 

            if (currentDialogueIndex < scene1Dialogues.Length)
            {
                dialogueText.text = scene1Dialogues[currentDialogueIndex];
            }
            else
            {
                currentState = 1;
                textBoxPanel.SetActive(false); 
                dialogueText.text = ""; 
                animCoroutine = StartCoroutine(PlayAnimation());
            }
        }
        else if (currentState == 1) // 【图2、图3动画】
        {
            if (animCoroutine != null) StopCoroutine(animCoroutine);
            
            currentState = 2;
            currentDialogueIndex = 0;
            backgroundImage.sprite = cutscene4;
            textBoxPanel.SetActive(true);
            
            if (scene4Dialogues.Length > 0)
                dialogueText.text = scene4Dialogues[0];
        }
        else if (currentState == 2) // 【图4】
        {
            currentDialogueIndex++;

            if (currentDialogueIndex < scene4Dialogues.Length)
            {
                dialogueText.text = scene4Dialogues[currentDialogueIndex];
            }
            else
            {
                // ✨ 图4没字了，切到图5
                currentState = 3;
                backgroundImage.sprite = cutscene5; 
                
                // 隐藏对话UI和右下角按钮
                textBoxPanel.SetActive(false);      
                nextButton.gameObject.SetActive(false); 
                
                // ✨ 显示右上角的跳关按钮！
                if (jumpSceneButton != null) jumpSceneButton.SetActive(true);
            }
        }
        else if (currentState == 3) 
        {
            // 图5已经是纯净画面了，玩家现在只能点右上角的枕头按钮来跳转场景
            Debug.Log("等待玩家点击右上角的跳关按钮...");
        }
    }

    IEnumerator PlayAnimation()
    {
        while (true)
        {
            backgroundImage.sprite = cutscene2;
            yield return new WaitForSeconds(0.5f);
            
            backgroundImage.sprite = cutscene3;
            yield return new WaitForSeconds(0.5f);
        }
    }
}