using Manager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class PlayerController : CharaController
{
    [SerializeField] private Input.InputReader _input;

    private CharaSkill[] _skills;
    private List<CharaController> _targets = new();
    private bool _isShowPopup = false;
    private Interact _curInteract = Interact.None;

    private enum Interact
    {
        None = 1,
        Potal = 2,

    }

    private void OnEnable()
    {
        _input.OnSkill += GetSkillInput;
    }

    private void OnDisable()
    {
        _input.OnSkill -= GetSkillInput;
    }

    private void LateUpdate()
    {
        Camera.main.transform.position = new Vector3(transform.position.x + 0.5f, transform.position.y + 0.5f, -10f);
    }

    public override void Init()
    {
        base.Init();
        Bind();

        // 서버에서 가져온 정보 연결 필요 (임시 작업)
        _skills = new CharaSkill[4];
        SetSkill(new int[]{ 10102, 0, 0, 10201 }); 
    }

    public bool SelectSkill(int key)
    {
        int index = key - 1;

        if (key > _skills.Length)
            return false;

        if (_skills[index] == null)
        {
            Debug.Log($"스킬이 없습니다 : {key}");
            return false;
        }

        _charaSkill = _skills[index];
        return true;
    }

    public override void Damaged(float damage)
    {
        // 서버에 데미지 전송하는걸로 변경 필요
        UserData.CharaInfo.OnDamaged(damage);
        Bind();

        base.Damaged(damage);
    }

    protected override void Bind()
    {
        _hp = UserData.CharaInfo.CharaStat.HP;
    }

    protected override void UpdateController()
    {
        switch (State)
        {
            case CharaState.Idle:
                GetDirInput(_input.input.GamePlay.MoveAction.ReadValue<Vector2>());
                GetDirInput(_input.input.GamePlay.MoveAction2.ReadValue<Vector2>());
                break;
            case CharaState.Move:
                GetDirInput(_input.input.GamePlay.MoveAction.ReadValue<Vector2>());
                GetDirInput(_input.input.GamePlay.MoveAction2.ReadValue<Vector2>());
                break;
            case CharaState.Interact:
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

    protected override void UpdateIdle()
    {
        // 이동
        if (Dir != MoveDir.None)
        {
            State = CharaState.Move;
            return;
        }

        // 스킬
        /*        if (Input.GetKey(KeyCode.Space))
                {
                    State = CharaState.Attack;
                    return;
                }*/
    }

    // 이동 키보드 입력
    private void GetDirInput(Vector2 dir)
    {
        if (dir == Vector2.up)
        {
            Dir = MoveDir.Up;
        }
        else if (dir == Vector2.down)
        {
            Dir = MoveDir.Down;
        }
        else if (dir == Vector2.left)
        {
            Dir = MoveDir.Left;
        }
        else if (dir == Vector2.right)
        {
            Dir = MoveDir.Right;
        }
        else
        {
            Dir = MoveDir.None;
        }
    }

    private void GetSkillInput(int key)
    {
        if (State == CharaState.Idle || State == CharaState.Move)
        {
            if (SelectSkill(key) == false)
                return;

            if (FindTarget())
            {
                State = CharaState.Attack;
                return;
            }
            else
            {
                Debug.Log("타겟을 찾을 수 없습니다.");
                return;
            }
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

    private void SetSkill(int[] skill)
    {
        for (int i = 0; i < _skills.Length; i++)
        {
            if (skill.Length > i)
            {
                if (skill[i] == 0)
                    _skills[i] = null;
                else
                    _skills[i] = new CharaSkill(skill[i]);
            }
        }
    }

    private bool FindTarget()
    {
        _targets.Clear();

        // 다수 공격
        if (_isWorld)
        {
            _targets = ObjectMgr.Instance.Find(CellPos, _charaSkill.SkillData.Range);
        }
        // 단일 공격
        else
        {
            MonsterController mc = ObjectMgr.Instance.Find(GetFrontCell()) as MonsterController;
            if (mc != null)
                _targets = new() { mc };
        }

        foreach (var tg in _targets)
        {
            if (tg.State != CharaState.Dead)
                return true;
        }

        return false;
    }

    protected override IEnumerator CoAttack()
    {
        yield return base.CoAttack();

        // 타겟 탐색        
        if (FindTarget() == false)
            yield break;

        foreach (CharaController target in _targets)
        {
            target.Damaged(_charaSkill.SkillData.Damage);
        }

        if (State == CharaState.Attack)
            State = CharaState.Idle;
        _coAttack = null;
    }

    protected override IEnumerator CoDead()
    {
        yield return base.CoDead();

        SceneMgr.Instance.SpwanPos = Vector3Int.zero;        
        SceneMgr.Instance.LoadMap(101);

        UserData.CharaInfo.Reset();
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
