using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AllItem")]
public class AllItem : ScriptableObject
{
    public static AllItem allItem;

    public List<Item> items;

    //获取物品的序数 如果没有返回-1
    public int GetItemOrder(Item item)
    {
        if (items.Contains(item))
            return items.IndexOf(item);
        else
            return -1;
    }

    private void OnEnable()
    {
        allItem = this;
    }
}