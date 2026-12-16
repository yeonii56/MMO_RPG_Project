using Data;
using Manager;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemPanel : MonoBehaviour, IPanel
{
    [SerializeField] private Transform _itemEquipGroup;  // 장착중인 아이템
    [SerializeField] private Transform _itemExtraGroup;  // 이외의 아이템

    private List<ItemPortrait> _itemPortList;
    private List<ItemInfo> _itemInfoList; // 정렬 추가할 예정

    public void Open()
    {
        _itemInfoList = UserData.ItemList.Values.ToList();
        SetExtraItemList();
        SetEquipPortList();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Refresh()
    {
        throw new System.NotImplementedException();
    }

    private void SetExtraItemList()
    {
        int cnt = _itemInfoList.Count;

        if (UserData.CharaInfo.CharaStat.MaxItemCnt < cnt)
        {
            Debug.LogError("Item MaxCount error : " + _itemInfoList.Count);
            cnt = UserData.CharaInfo.CharaStat.MaxItemCnt;
        }

        _itemPortList = _itemExtraGroup.GetComponentsInChildren<ItemPortrait>().ToList();

        for (int i = 0; i < cnt; i++)
        {
            while (_itemPortList.Count <= i)
            {
                GameObject obj = AddressableMgr.Instance.GetAsset<GameObject>("ItemPortrait");
                ItemPortrait p = Instantiate(obj, _itemExtraGroup).GetComponent<ItemPortrait>();
                _itemPortList.Add(p);
            }

            _itemPortList[i].SetItem(_itemInfoList[i]);
        }
    }

    private void SetEquipPortList()
    {
        for (int i = 0; i < _itemEquipGroup.childCount; i++)
        {
            ItemPortrait p = _itemEquipGroup.GetChild(i).GetComponent<ItemPortrait>();

            if (p != null)
            {
                Debug.LogError("ItemPortrait nou found");
                return;
            }

            if (UserData.EquipItemList.Length <= i)
            {
                Debug.LogError("EquipItemList Count Error : " + UserData.EquipItemList.Length);
                return;
            }

            p.SetItem(UserData.EquipItemList[i]);
        }
    }
}
