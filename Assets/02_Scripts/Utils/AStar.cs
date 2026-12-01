using Manager;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AStar
{
    private List<Node> _openList = new();
    private HashSet<Vector3Int> _closeList = new();
    private Vector3Int _destCell; // 목표 위치
    private Node _curNode; // 현재 노드

    public List<Vector3Int> FindPath(Vector3Int startCell, Vector3Int destCell)
    {
        // 초기화
        _curNode = new Node(startCell);
        _destCell = destCell;
        _openList.Clear();
        _closeList.Clear();
        _openList.Add(_curNode);

        while (_openList.Count > 0)
        {
            // F 가장 작은 노드를 현재 노드로 저장한다
            _curNode = Pop();
            if (!_closeList.Add(_curNode.Cell))
                continue;

            // 목표지점에 도착했는지 확인
            if (_curNode.Cell == _destCell)
            {
                return GetPath();
            }

            // 상하좌우 cell에 노드 만들어서 F값 순서대로 오픈리스트에 넣는다
            Vector3Int posL = new Vector3Int(_curNode.Cell.x - 1, _curNode.Cell.y);
            Vector3Int posR = new Vector3Int(_curNode.Cell.x + 1, _curNode.Cell.y);
            Vector3Int posT = new Vector3Int(_curNode.Cell.x, _curNode.Cell.y + 1);
            Vector3Int posB = new Vector3Int(_curNode.Cell.x, _curNode.Cell.y - 1);
            if (SceneMgr.Instance.CurMap.CanGo(posL)) Add(posL);
            if (SceneMgr.Instance.CurMap.CanGo(posR)) Add(posR);
            if (SceneMgr.Instance.CurMap.CanGo(posT)) Add(posT);
            if (SceneMgr.Instance.CurMap.CanGo(posB)) Add(posB);
        }

        // 경로 없음
        return null;
    }

    private List<Vector3Int> GetPath()
    {
        List<Vector3Int> path = new();

        for (Node n = _curNode; n != null; n = n.Parent)
        {
            path.Add(n.Cell);
        }

        path.RemoveAt(path.Count - 1); // 이동할 경로이기 때문에 시작 위치는 제거
        path.Reverse();
        return path;
    }


    // OpenList에 노드의 F -> H 값이 큰 순서로 정렬해서 넣는다. _closeList에 있는지도 체크
    private void Add(Vector3Int cell)
    {
        if (_closeList.Contains(cell))
            return;

        Node n = new Node(cell);
        n.SetNode(_curNode, _destCell);

        int index = 0;
        for (int i = _openList.Count - 1; i >= 0; i--)
        {
            if (_openList[i].Cell == cell)
                return;

            index = i;
            if (_openList[i].F > n.F || (_openList[i].F == n.F && _openList[i].H > n.H))
            {
                index++;
                break;
            }
        }
        _openList.Insert(index, n);
    }

    // F 큰 순으로 정렬되어 있다. 가장 뒤가 가장 작은 값
    private Node Pop()
    {
        int last = _openList.Count - 1;
        Node n = _openList[last];
        _openList.RemoveAt(last);
        return n;
    }
}

public class Node
{
    public Vector3Int Cell { get; private set; } // 노드 위치
    public Node Parent { get; private set; } // 부모 노드 (직전 노드)
    public int G { get; private set; } // 시작 노드에서 현재 노드까지의 거리
    public int H { get; private set; } // 현재 노드에서 목표 노드까지의 거리
    public int F { get; private set; } // G + H

    public Node(Vector3Int cell)
    {
        Cell = cell;
    }

    public void SetNode(Node parent, Vector3Int destCell)
    {
        Parent = parent;

        G = Parent.G + 1;
        H = Math.Abs(destCell.x - Cell.x) + Math.Abs(destCell.y - Cell.y);
        F = G + H;
    }
}
