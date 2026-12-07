using UnityEngine;
using Data;
using System;

public class MainUI : MonoBehaviour
{
    [SerializeField] private CharaInfoPanel _charaInfoPanel;

    public void Open()
    {
        gameObject.SetActive(true);
        _charaInfoPanel.Init();
    }
}
