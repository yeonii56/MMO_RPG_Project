using Manager;
using UnityEngine;

public class TitleScene : MonoBehaviour
{
    private void Start()
    {
        Init();
    }

    public void ClickStartBtn()
    {
        // 1. 버튼 사라짐

        // 2. 유저 정보 가져옴 (서버에서 받는걸로 수정)
        UserData.UpDateCharaInfo(new Data.CharaInfo());
        // 3. 씬 이동
        _ = SceneMgr.Instance.LoadScene("MainScene", 101);
    }

    private void Init()
    {
        DBMgr.Init();
        SetData();
    }

    // 서버에서 데이터 받아오게 수정
    private void SetData()
    {
        SceneMgr.Instance.SpwanPos = Vector3Int.zero;
    }
}
