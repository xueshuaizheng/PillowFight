using UnityEngine;
using System.Collections.Generic;

public class EnlargeEffect : MonoBehaviour, IPillowEffect
{
    [Header("变大参数")]
    public float scaleMultiplier = 2f;    // 放大倍数（默认5倍）

    // 存储所有需要缩放的Transform及其初始本地缩放
    private Dictionary<Transform, Vector3> originalScales = new Dictionary<Transform, Vector3>();

    private void Awake()
    {
        // 递归记录当前物体及其所有子物体的初始本地缩放
        RecordScalesRecursive(transform);
        Debug.Log($"EnlargeEffect 记录了 {originalScales.Count} 个变换的原始缩放");
    }

    private void RecordScalesRecursive(Transform t)
    {
        originalScales[t] = t.localScale;
        foreach (Transform child in t)
        {
            RecordScalesRecursive(child);
        }
    }

    public void OnThrow(Pillow pillow)
    {
        // 对所有记录的Transform应用缩放：初始缩放 × 倍数
        foreach (var kvp in originalScales)
        {
            if (kvp.Key != null) // 防止物体被销毁
            {
                kvp.Key.localScale = kvp.Value * scaleMultiplier;
            }
        }
        Debug.Log($"🎯 变大效果触发！倍数：{scaleMultiplier}，已缩放 {originalScales.Count} 个变换");
    }

    public void OnHit(GameObject target)
    {
        // 击中时无额外效果（可根据需要扩展）
    }
}