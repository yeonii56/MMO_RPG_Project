using Data;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPortrait : MonoBehaviour
{
    [SerializeField] private GameObject _root;
    [SerializeField] private Image _bg;
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _cntLabel;

    private ItemInfo _itemInfo;

    public void Init()
    {
        _itemInfo = null;
        _root.SetActive(false);
    }

    public void SetItem(ItemInfo info)
    {
        if (info == null)
        {
            Init();
            return;
        }

        _itemInfo = info;
        _icon.sprite = AddressableMgr.Instance.GetAsset<Sprite>(_itemInfo.ItemData.Icon);
        _cntLabel.SetText(_itemInfo.Cnt.ToString("#,##0"));
        _root.SetActive(true);
    }
}
