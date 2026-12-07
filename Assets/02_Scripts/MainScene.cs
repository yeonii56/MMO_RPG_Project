using Manager;
using UnityEngine;

public class MainScene : MonoBehaviour
{
    private PlayerController _player;

    private void Start()
    {
        Init();
    }

    private async void Init()
    {
        while (true)
        {
            await Awaitable.EndOfFrameAsync();

            if (!SceneMgr.Instance._isChangeMap && !SceneMgr.Instance._isLoading)
                break;
        }

        if (_player == null)
            MakeChara("Player");

        UIMgr.Instance.OpenMainPanel();
    }

    private void MakeChara(string name)
    {
        GameObject asset = Manager.AddressableMgr.Instance.GetAsset<GameObject>(name);
        if (asset == null)
            return;

        GameObject obj = Instantiate(asset);

        if (obj.TryGetComponent<PlayerController>(out var _player))
        {
            _player.CellPos = SceneMgr.Instance.SpwanPos;
        }
    }
}
