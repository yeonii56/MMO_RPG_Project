using Manager;
using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static Define;

public class CharaController : MonoBehaviour
{
    [SerializeField] protected Animator _anim;
    [SerializeField] protected Transform _trans;
    public Vector3Int CellPos { get; set; } = Vector3Int.zero;

    protected CharaSkill _charaSkill; // 기본 공격
    protected Coroutine _coAttack;
    protected Coroutine _coDead;

    protected float _speed = 5f;
    protected float _hp = 100f; // 기본 체력
    protected bool _isWorld = false; // 다수 공격인지

    protected CharaState _state = CharaState.Idle;
    protected virtual CharaState State
    {
        get { return _state; }
        set
        {
            if (value == _state)
                return;

            _state = value;
            UpdateAnimation();

            if (_coAttack != null)
            {
                StopCoroutine(_coAttack);
                _coAttack = null;
            }
        }
    }
    private MoveDir _lastDir = MoveDir.Left;
    private MoveDir _dir = MoveDir.None;
    protected MoveDir Dir
    {
        get
        {
            return _dir;
        }
        set
        {
            if (value == _dir)
                return;

            _dir = value;
            if (value != MoveDir.None)
                _lastDir = value;

            UpdateAnimation();
        }
    }

    void Start()
    {
        Init();
    }

    void Update()
    {
        UpdateController();
    }

    public Vector3Int GetFrontCell()
    {
        Vector3Int cell = CellPos;

        switch (_lastDir)
        {
            case MoveDir.Up:
                cell += Vector3Int.up;
                break;
            case MoveDir.Down:
                cell += Vector3Int.down;
                break;
            case MoveDir.Right:
                cell += Vector3Int.right;
                break;
            case MoveDir.Left:
                cell += Vector3Int.left;
                break;
        }
        return cell;
    }

    public void OnDamaged(float damage)
    {
        _hp -= damage;
        Debug.Log("OnDamaged : " + gameObject.name);

        if (_hp <= 0)
        {
            State = CharaState.Dead;
        }
    }

    public virtual void Init()
    {
        State = Define.CharaState.Idle;
        Dir = Define.MoveDir.None;

        transform.position = Manager.SceneMgr.Instance.GetCelltoWorld(CellPos);
    }

    protected virtual void UpdateController()
    {
        switch (State)
        {
            case CharaState.Idle:
                UpdateIdle();
                break;
            case CharaState.Move:
                UpdateMove();
                break;
            case CharaState.Attack:
                UpdateAttack();
                break;
            case CharaState.Dead:
                UpdateDead();
                break;
        }
    }

    // 애니메이션 업데이트
    protected virtual void UpdateAnimation()
    {
        switch (State)
        {
            case CharaState.Idle:
                _anim.Play("Idle");
                break;
            case CharaState.Move:
                _anim.Play("Run");

                float x = Mathf.Abs(_trans.localScale.x);

                if (Dir == MoveDir.Right)
                {
                    _trans.localScale = new Vector3(x, _trans.localScale.y, _trans.localScale.z);
                }
                else if (Dir == MoveDir.Left)
                {
                    _trans.localScale = new Vector3(-x, _trans.localScale.y, _trans.localScale.z);
                }
                break;
            case CharaState.Attack:
                _anim.Play("Attack");
                break;
            case CharaState.Dead:
                _anim.Play("Die");
                break;
            default:
                break;
        }
    }

    protected virtual void UpdateIdle()
    {
    }

    protected virtual void UpdateMove()
    {
        if (State == CharaState.Move)
        {
            Vector3 destPos = Manager.SceneMgr.Instance.GetCelltoWorld(CellPos);
            Vector3 moveDir = destPos - transform.position;

            if (moveDir.magnitude < _speed * Time.deltaTime)
            {
                transform.position = destPos;
                MoveToNextPos();
            }
            else
            {
                transform.position += moveDir.normalized * _speed * Time.deltaTime;
                State = CharaState.Move;
            }
        }
    }

    protected virtual void UpdateAttack()
    {
        if (_coAttack == null)
        {
            if (_charaSkill == null)
                _charaSkill = new CharaSkill(0);

            _coAttack = StartCoroutine(CoAttack());
        }
    }

    protected virtual void UpdateDead()
    {
    }

    protected virtual void MoveToNextPos()
    {
        if (_dir == MoveDir.None)
        {
            State = CharaState.Idle;
            return;
        }

        Vector3Int destPos = CellPos;

        switch (_dir)
        {
            case MoveDir.Up:
                destPos += Vector3Int.up;
                break;
            case MoveDir.Down:
                destPos += Vector3Int.down;
                break;
            case MoveDir.Left:
                destPos += Vector3Int.left;
                break;
            case MoveDir.Right:
                destPos += Vector3Int.right;
                break;
        }

        if (Manager.SceneMgr.Instance.CurMap.CanGo(destPos) && ObjectMgr.Instance.Find(destPos) == null)
        {
            CellPos = destPos;
        }
    }

    protected MoveDir SetDir(Vector3Int moveCell)
    {
        MoveDir dir = MoveDir.None;

        if (moveCell.x > 0)
            dir = MoveDir.Right;
        else if (moveCell.x < 0)
            dir = MoveDir.Left;
        else if (moveCell.y > 0)
            dir = MoveDir.Up;
        else if (moveCell.y < 0)
            dir = MoveDir.Down;
        else
            dir = MoveDir.None;

        return dir;
    }

    protected virtual IEnumerator CoAttack()
    {
        yield return null;
    }

    protected virtual IEnumerator CoDead()
    {
        yield return new WaitForSeconds(1f);
        _anim.Rebind();
        _coDead = null;
    }
}
