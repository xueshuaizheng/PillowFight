using UnityEngine;

public class BaseItem : MonoBehaviour
{
    public string itemName = "Pillow";

    // 虚方法：捡起道具
    public virtual void PickUp()
    {
        Debug.Log($"{itemName} 被捡起了");
    }

    // 虚方法：使用道具
    public virtual void Use()
    {
        Debug.Log($"使用道具：{itemName}");
    }
}