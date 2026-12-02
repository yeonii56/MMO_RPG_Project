using Manager;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectMgr : Singleton<ObjectMgr>
{
    private List<CharaController> _objects = new List<CharaController>();

    public void Add(CharaController obj)
    {
        _objects.Add(obj);
    }

    public void Remove(CharaController obj)
    {
        _objects.Remove(obj);
    }

    public void Clear()
    {
        if (_objects.Count > 0)
            _objects.Clear();
    }

    public CharaController Find(Vector3Int cellPos)
    {
        CharaController cc = _objects.Find(x => x.gameObject.activeSelf && x.CellPos == cellPos);
        return cc;
    }

    // 해당 거리 안에 CharaController가 있는지, Range는 거리 (1이면 1칸 거리 (3*3)
    public List<CharaController> Find(Vector3Int cellPos, int range)
    {
        List<CharaController> charas = new();
        foreach (CharaController chara in _objects)
        {
            if (chara.gameObject.activeSelf)
            {
                if (SearchRange(cellPos, chara.CellPos, range))
                    charas.Add(chara);
            }
        }
        return charas;
    }

    public bool SearchRange(Vector3Int myPos, Vector3Int targetPos, int range)
    {
        return (MathF.Abs(targetPos.x - myPos.x) <= range &&
                MathF.Abs(targetPos.y - myPos.y) <= range);

    }

    public CharaController Find(Func<CharaController, bool> func)
    {
        foreach (var obj in _objects)
        {
            if (obj.gameObject.activeSelf == false)
                continue;

            if (func(obj))
                return obj;
        }

        return null;
    }
}
