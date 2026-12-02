using Manager;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class PlayerController : CharaController
{
    private List<CharaSkill> _skills;
    private bool _isShowPopup = false;
    private Interact _curInteract = Interact.None;

    private enum Interact
    {
        None = 1,
        Potal = 2,

    }

    private void LateUpdate()
    {
        Camera.main.transform.position = new Vector3(transform.position.x + 0.5f, transform.position.y + 0.5f, -10f);
    }

    public override void Init()
    {
        base.Init();

        // 서버에서 가져온 정보 연결 필요 (임시 작업)
        int[] skill = { 10102, 10201 };

        _skills = new List<CharaSkill>();
        foreach (var s in skill)
        {
            _skills.Add(new CharaSkill(s));
        }
    }

    public void SetSkill(int i)
    {
        if (_skills.Count <= i)
        {
            _charaSkill = _skills[0];
            return;
        }

        _charaSkill = _skills[i];
    }

    protected override void UpdateController()
    {
        switch (State)
        {
            case CharaState.Idle:
                GetDirInput();
                GetInteractInput();
                break;
            case CharaState.Move:
                GetDirInput();
                break;
            case CharaState.Interact:
                UpdateInteract();
                break;
            case CharaState.Attack:
                break;
            case CharaState.Dead:
                break;
        }

        base.UpdateController();
    }

    protected override void UpdateMove()
    {
        base.UpdateMove();

        if (SceneMgr.Instance.CurMap.CanInteract(CellPos))
            State = CharaState.Interact;
    }

    public void UpdateInteract()
    {
    }

    protected override void UpdateIdle()
    {
        // 이동
        if (Dir != MoveDir.None)
        {
            State = CharaState.Move;
            return;
        }

        // 스킬
        if (Input.GetKey(KeyCode.Space))
        {
            State = CharaState.Attack;
            return;
        }
    }

    protected override void UpdateDead()
    {
        // UI 팝업 -> 버튼 클릭하면 넘어가게 수정
        /*        CellPos = Vector3Int.zero;
                transform.position = SceneMgr.Instance.GetCelltoWorld(CellPos);*/
    }

    // 이동 키보드 입력
    private void GetDirInput()
    {
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            Dir = MoveDir.Up;
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            Dir = MoveDir.Down;
        }
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            Dir = MoveDir.Left;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            Dir = MoveDir.Right;
        }
        else
        {
            Dir = MoveDir.None;
        }
    }

    // 상호작용 키보드 입력
    private void GetInteractInput()
    {
        switch (_curInteract)
        {
            case Interact.None:
                break;
            case Interact.Potal:

                break;
            default:
                break;
        }
    }

    protected override IEnumerator CoAttack()
    {
        List<CharaController> targets;

        // 다수 공격
        if (_isWorld)
        {
            targets = ObjectMgr.Instance.Find(CellPos, _charaSkill.SkillData.Range);

            if (targets.Count == 0)
            {
                State = CharaState.Idle;
                yield break;
            }
        }
        // 단일 공격
        else
        {
            MonsterController mc = ObjectMgr.Instance.Find(GetFrontCell()) as MonsterController;
            if (mc == null)
            {
                State = CharaState.Idle;
                yield break;
            }
            targets = new() { mc };
        }

        // 시간 대기
        yield return new WaitForSeconds(_charaSkill.SkillData.Duration);

        foreach (CharaController target in targets)
        {
            target.OnDamaged(_charaSkill.SkillData.Damage);
        }
        State = CharaState.Idle;
        _coAttack = null;
    }

    // 상호작용 체크 (일단 사용X)
    private void CheckInteract(int interact)
    {
        _curInteract = (Interact)interact;

        if (interact < (int)Interact.None)
            return;

        switch (_curInteract)
        {
            // 포탈
            case Interact.Potal:
                _isShowPopup = true;
                UIMgr.Instance.OpenKeyAlertPopup("E");
                break;
        }
    }
}
