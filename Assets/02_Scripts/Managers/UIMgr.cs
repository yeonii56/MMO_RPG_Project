using DG.Tweening;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UIMgr : Singleton<UIMgr>
{
    [Header("Panel")]
    [SerializeField] private MainUI _mainUI;
    [SerializeField] private ItemPanel _itemPanel;
    [SerializeField] private SkillPanel _skillPanel;
    [SerializeField] private Image _fadePanel;

    [Header("Popup")]
    [SerializeField] private KeyAlertPopup _keyAlertPopup;

    private IPanel _curPanel;
    public event Func<Task> OnFade;

    protected override void Awake()
    {
        base.Awake();
    }

    public void OpenKeyAlertPopup(string key)
    {
        _keyAlertPopup.Open(key);
    }

    public void OpenMainPanel()
    {
        _mainUI.Open();
    }

    public void OpenItemPanel()
    {
        _curPanel = _itemPanel;
        _itemPanel.Open();
    }

    public void CloseCurPanel()
    {
        if (_curPanel != null)
            _curPanel.Close();
    }

    public void CloseKeyAlertPopup()
    {
        _keyAlertPopup.Close();
    }

    public async Task ShowFade()
    {
        float duration = 1f;

        // 페이드 아웃
        _fadePanel.gameObject.SetActive(true);
        _fadePanel.color = new Color32(0, 0, 0, 0);
        _fadePanel.DOColor(new Color32(0, 0, 0, 255), duration / 2f);
        await Awaitable.WaitForSecondsAsync(duration / 2f);

        OnFade?.Invoke();

        // 페이드 인
        _fadePanel.color = new Color32(0, 0, 0, 255);
        _fadePanel.DOColor(new Color32(0, 0, 0, 0), duration / 2f).OnComplete(() => _fadePanel.gameObject.SetActive(false));
        await Awaitable.WaitForSecondsAsync(duration / 2f);

        OnFade = null;
    }
}
