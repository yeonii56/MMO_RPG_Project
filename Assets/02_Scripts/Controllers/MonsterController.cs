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

    [SerializeField]
    private CharaController _target;
    private float _searchRange = 5f;
    [SerializeField]
    private Vector3Int _destCellPos;
    private Coroutine _coDead;
    private Coroutine _coPatrol; // 정찰
    private Coroutine _coSearch; // 탐색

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

    public override void Init()
    {
        base.Init();

        _speed = 3f;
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
        _coDead = StartCoroutine(DeadCoroutine());
    }

    protected override void MoveToNextPos()
    {
        Vector3Int destPos = _destCellPos;

        if (_target != null)
            _destCellPos = _target.CellPos;

        // A* 경로 가져오기
        List<Vector3Int> path = SceneMgr.Instance.GetPath(CellPos, destPos);
        if (path == null || (_target != null && path.Count > 10))
        {
            _target = null;
            State = CharaState.Idle;
            return;
        }

        Vector3Int nextPos = path[0];
        Vector3Int moveCellDir = nextPos - CellPos;

        if (moveCellDir.x > 0)
            Dir = MoveDir.Right;
        else if (moveCellDir.x < 0)
            Dir = MoveDir.Left;
        else if (moveCellDir.y > 0)
            Dir = MoveDir.Up;
        else if (moveCellDir.y < 0)
            Dir = MoveDir.Down;
        else
            Dir = MoveDir.None;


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
    IEnumerator CoPatrol()
    {
        float time = UnityEngine.Random.Range(1, 4);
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
    IEnumerator CoSearch()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            _target = ObjectMgr.Instance.Find((obj) =>
            {
                if (obj.TryGetComponent<PlayerController>(out var player) == false)
                    return false;
                if ((player.CellPos - CellPos).magnitude < _searchRange)
                    return true;
                return false;
            });
        }
    }

    IEnumerator DeadCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        _anim.Rebind();
        OnDead?.Invoke(this);
        _coDead = null;
    }
}
