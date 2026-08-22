using UnityEngine;

public interface IPillowEffect
{
    // 当枕头被投出时调用
    void OnThrow(Pillow pillow);

    // 当枕头击中目标时调用（target 是被击中的物体）
    void OnHit(GameObject target);
}