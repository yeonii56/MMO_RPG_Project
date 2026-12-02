using Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class MonsterController : CharaController
{
    public MonsterData MonsterData { get; private set; }
    public event Action<MonsterController> OnDead;

    private Coroutine _coPatrol; // 정찰
    private Coroutine _coSearch; // 탐색
    private CharaController _target;
    private Vector3Int _destCellPos;
    private int _searchRange = 3; // (1 이면 3*3)

    protected override CharaState State
    {
        get { return _state; }
        set
        {
            base.State = value;

            if (_coPatrol != null)
            {
                StopCoroutine(_coPatrol);
                _coPatrol = null;
            }
            if (_coSearch != null)
            {
                StopCoroutine(_coSearch);
                _coSearch = null;
            }
        }
    }

    public void Init(MonsterData data)
    {
        MonsterData = data;
        _charaSkill = new CharaSkill(data.Skill);

        _speed = 3f;
    }

    protected override void UpdateIdle()
    {
        base.UpdateIdle();

        if (_coPatrol == null)
        {
            _coPatrol = StartCoroutine(CoPatrol());
        }
        if (_coSearch == null)
        {
            _coSearch = StartCoroutine(CoSearch());
        }
    }

    protected override void UpdateDead()
    {
        _coDead = StartCoroutine(CoDead());
    }    

    protected override void MoveToNextPos()
    {
        Vector3Int destPos = _destCellPos;

        if (_target != null)
        {
            destPos = _target.CellPos;
            Vector3Int dir = destPos - CellPos;

            // 타겟에 도착
            if (ObjectMgr.Instance.SearchRange(CellPos, _target.CellPos, _charaSkill.SkillData.Range))
            {
                Dir = SetDir(dir);
                State = CharaState.Attack;
                return;
            }
        }

        // A* 경로 가져오기
        List<Vector3Int> path = SceneMgr.Instance.GetPath(CellPos, destPos);

        if (_target != null && path != null)
        {            
            // 타겟이 너무 멀어짐
            if (ObjectMgr.Instance.SearchRange(CellPos, _target.CellPos, _searchRange) == false)
            {
                _target = null;
                State = CharaState.Idle;
                return;
            }
        }
        
        if (path == null || path.Count == 0)
        {
            State = CharaState.Idle;
            return;
        }

        Vector3Int nextPos = path[0];
        Vector3Int moveCellDir = nextPos - CellPos;
        Dir = SetDir(moveCellDir);

        if (Manager.SceneMgr.Instance.CurMap.CanGo(nextPos) && ObjectMgr.Instance.Find(nextPos) == null)
        {
            CellPos = nextPos;
        }
        else
        {
            State = CharaState.Idle;
        }
    }

    private bool TargetIsNull()
    {
        if (_target == null || !ObjectMgr.Instance.SearchRange(CellPos, _target.CellPos, _charaSkill.SkillData.Range))
        {
            return true;
        }

        return false;
    }

    // 정찰
    private IEnumerator CoPatrol()
    {
        float time = UnityEngine.Random.Range(2, 5);
        yield return new WaitForSeconds(time);

        for (int i = 0; i < 2; i++)
        {
            Vector3Int rand = new Vector3Int()
            {
                x = UnityEngine.Random.Range(-5, 6),
                y = UnityEngine.Random.Range(-5, 6),
                z = 0
            };

            if (SceneMgr.Instance.CurMap.CanGo(rand) && ObjectMgr.Instance.Find(rand) == null)
            {
                _destCellPos = CellPos + rand;
                State = CharaState.Move;
                yield break;
            }
        }

        State = CharaState.Idle;
    }

    // 타겟(플레이어) 찾기
    private IEnumerator CoSearch()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);

            if (_target != null)
            {
                State = CharaState.Move;
                yield break;
            }

            _target = ObjectMgr.Instance.Find((obj) =>
            {
                if (obj.TryGetComponent<PlayerController>(out var player) == false)
                    return false;
                return ObjectMgr.Instance.SearchRange(CellPos, obj.CellPos, _searchRange);
            });
        }
    }

    protected override IEnumerator CoAttack()
    {
        // 데미지 판정
        if (_target == null || !ObjectMgr.Instance.SearchRange(CellPos, _target.CellPos, _charaSkill.SkillData.Range))
        {
            State = CharaState.Idle;
            yield break;
        }

        // 시간 대기
        yield return new WaitForSeconds(_charaSkill.SkillData.Duration);
        
        // 공격모션 후 타겟이 안에 있으면 데미지
        if (TargetIsNull() == false)
        {
            _target.OnDamaged(_charaSkill.SkillData.Damage);
        }

        State = CharaState.Idle;
        _coAttack = null;
    }

    protected override IEnumerator CoDead()
    {
        yield return base.CoDead();
        OnDead?.Invoke(this);
    }
}
