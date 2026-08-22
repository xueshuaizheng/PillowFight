using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PillowUIDataList", menuName = "Game/UI/Pillow UI Data List")]
public class PillowUIDataList : ScriptableObject
{
    public List<PillowUIData> items = new List<PillowUIData>();

    public PillowUIData Get(PillowType type)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].pillowType == type)
            {
                return items[i];
            }
        }
        return null;
    }
}