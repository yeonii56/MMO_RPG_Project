using Data;
using System.Collections.Generic;

public class UserData
{
    public static readonly CharaInfo CharaInfo = new();
    public static Dictionary<int, ItemInfo> ItemList;
    public static ItemInfo[] EquipItemList = new ItemInfo[5]; // 장착중인 아이템

    public static void UpDateCharaInfo(CharaInfo info)
    {
        CharaInfo.Set(info);
    }

    public static void updateItemInfoList(List<ItemInfo> infoList)
    {
        foreach (var info in infoList)
        {
            UpdateItemInfo(info);
        }
    }

    public static void UpdateItemInfo(ItemInfo info)
    {
        if (info.EquipIdx == 0)
        {
            if (ItemList.TryGetValue(info.Idx, out info) == false)
            {
                ItemList.Add(info.Idx, info);
            }
        }
        // 장착 중
        else
        {
            EquipItemList[info.EquipIdx - 1] = info;
        }

    }
}
