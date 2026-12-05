using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIMgr : Singleton<UIMgr>
{
    [Header("Panel")]
    [SerializeField] private Image _fadePanel;

    [Header("Popup")]
    [SerializeField] private KeyAlertPopup _keyAlertPopup;

    protected override void Awake()
    {
        base.Awake();
    }

    public void OpenKeyAlertPopup(string key)
    {
        if (_keyAlertPopup != null)
        {
            _keyAlertPopup.Open(key);
        }
    }

    public void CloseKeyAlertPopup()
    {
        if (_keyAlertPopup != null)
        {
            _keyAlertPopup.Close();
        }
    }

    public float ShowFade(bool fadeOut) // or fadeIn
    {
        float duration = 0f;

        if (_fadePanel != null)
        {
            duration = 1f;
            _fadePanel.gameObject.SetActive(true);

            if (fadeOut)
            {
                _fadePanel.color = new Color32(0, 0, 0, 0);
                _fadePanel.DOColor(new Color32(0, 0, 0, 255), duration);
            }
            else
            {
                _fadePanel.color = new Color32(0, 0, 0, 255);
                _fadePanel.DOColor(new Color32(0, 0, 0, 0), duration).OnComplete(() => _fadePanel.gameObject.SetActive(false));
            }            
        }

        return duration;
    }
}
