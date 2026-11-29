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
