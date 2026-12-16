using DG.Tweening;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharaInfoPanel : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private RectTransform _BarRoot;
    [SerializeField] private RectTransform _HpBar;
    [SerializeField] private RectTransform _MpBar;
    [SerializeField] private RectTransform _ExpBar;
    [SerializeField] private TextMeshProUGUI _HpLabel;
    [SerializeField] private TextMeshProUGUI _MpLabel;
    [SerializeField] private TextMeshProUGUI _ExpLabel;
    [SerializeField] private TextMeshProUGUI _LvLabel;
    [SerializeField] private TextMeshProUGUI _NameLabel;

    public void OnEnable()
    {
        UserData.CharaInfo.OnHpChanged += SetStats;
    }

    public void OnDisable()
    {
        UserData.CharaInfo.OnHpChanged -= SetStats;
    }

    public void Init()
    {
        SetName();
        SetIcon();
        SetStats();
        SetLv();
    }
    private void SetName()
    {
        _NameLabel.SetText($"{UserData.CharaInfo.Name}");
    }

    private void SetIcon()
    {
        _icon.sprite = AddressableMgr.Instance.GetAtlas("Icon", UserData.CharaInfo.CharaData.Icon);
    }

    private void SetStats()
    {
        float maxW = _BarRoot.rect.width;

        _HpBar.DOSizeDelta(new Vector2(GetRatio(UserData.CharaInfo.CharaStat.HP, UserData.CharaInfo.CharaData.MaxHP) * maxW, _HpBar.rect.height), 0.2f);
        _MpBar.DOSizeDelta(new Vector2(GetRatio(UserData.CharaInfo.CharaStat.MP, UserData.CharaInfo.CharaData.MaxMP) * maxW, _MpBar.rect.height), 0.2f);
        _HpLabel.SetText($"{UserData.CharaInfo.CharaStat.HP}/{UserData.CharaInfo.CharaData.MaxHP}");
        _MpLabel.SetText($"{UserData.CharaInfo.CharaStat.MP}/{UserData.CharaInfo.CharaData.MaxMP}");
    }

    private void SetLv()
    {
        float maxW = _BarRoot.rect.width;

        _ExpBar.DOSizeDelta(new Vector2(GetRatio(UserData.CharaInfo.CharaStat.EXP, UserData.CharaInfo.CharaData.MaxEXP) * maxW, _ExpBar.rect.height), 0.2f);
        _ExpLabel.SetText($"{UserData.CharaInfo.CharaStat.EXP}/{UserData.CharaInfo.CharaData.MaxEXP}");
        _LvLabel.SetText($"Lv.{UserData.CharaInfo.CharaStat.LV}");
    }

    private float GetRatio(float current, float max)
    {
        if (max <= 0f)
        {
            Debug.LogError("max value error : " + max);
            return 0f;
        }
        return Mathf.Clamp01(current / max);
    }
}
