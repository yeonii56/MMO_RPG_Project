using Manager;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class MonsterController : CharaController
{
    public int MonsterId { get; private set; }
    public event Action<MonsterController> OnDead;

    private Coroutine _coPatrol; // 정찰
    private Coroutine _coSearch; // 탐색
    private CharaController _target;
    private float _searchRange = 5f;
    private float _attackRange = 1.1f;
    private Vector3Int _destCellPos;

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
            if (value != CharaState.Move && _target != null)
            {
                _target = null;
            }
        }
    }

    public override void Init()
    {
        base.Init();

        _speed = 3f;
        _damage = 0f;
        State = CharaState.Idle;
        Dir = MoveDir.None;
    }

    public void Init(int id)
    {
        MonsterId = id;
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
            if (dir.magnitude <= _attackRange)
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
            if ((destPos - CellPos).magnitude > _searchRange)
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
                if ((CellPos - player.CellPos).magnitude < _searchRange)
                    return true;
                return false;
            });
        }
    }

    protected override IEnumerator CoAttack()
    {
        // 데미지 판정
        PlayerController pc = ObjectMgr.Instance.Find(GetFrontCell()) as PlayerController;
        if (pc == null)
        {
            State = CharaState.Idle;
            yield break;
        }

        pc.OnDamaged(_damage);

        // 시간 대기
        yield return new WaitForSeconds(1f);
        State = CharaState.Idle;
        _coAttack = null;
    }

    private IEnumerator CoDead()
    {
        yield return new WaitForSeconds(1f);
        _anim.Rebind();
        OnDead?.Invoke(this);
        _coDead = null;
    }
}
