using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Manager
{
    public class SceneMgr : Singleton<SceneMgr>
    {
        public MapData CurMap;
        public Vector3Int SpwanPos;

        private AStar _aStar = new();
        private Dictionary<int, MapData> _mapData = new();
        private Grid _grid;
        private GameObject _map;
        public bool _isChangeMap { get; private set; } = false;
        public bool _isLoading { get; private set; } = false;
        public Grid CurGrid { get { return _grid; } }
       
        // 씬 로드
        public async Task LoadScene(string sceneName, int mapId = 0)
        {
            if (_isLoading) return;
            _isLoading = true;

            try
            {
                await AddressableMgr.Instance.StartLoadAssets();

                var op = SceneManager.LoadSceneAsync(sceneName);
                if (op == null)
                    throw new InvalidOperationException($"Scene not found : {sceneName}");

                await op;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                AddressableMgr.Instance.UnloadMap();
            }
            finally
            {
                if (mapId != 0)
                    await ChangeMap(mapId);

                _isLoading = false;
            }
        }

        // 맵 로드
        public void LoadMap(int mapid)
        {
            if (DBMgr.Map_TB.MapList.TryGetValue(mapid, out var map) == false)
            {
                Debug.LogError($"mapListData error : {map}");
                map = new MapListData();
            }

            // 씬 교체
            if (map.Scene != CurMap.mapListData.Scene)
            {
                UIMgr.Instance.OnFade += () => SceneMgr.Instance.LoadScene(map.Scene, mapid);
            }
            else
            {
                UIMgr.Instance.OnFade += () => SceneMgr.Instance.ChangeMap(mapid);
            }

            _ = UIMgr.Instance.ShowFade();
        }

        // 맵 교체
        private async Task ChangeMap(int mapId)
        {
            if (_isChangeMap)
                return;

            try
            {
                _isChangeMap = true;

                // 맵 데이터 교체
                SetMapData(mapId);

                // 맵 제거
                if (_map != null)
                {
                    Destroy(_map);
                    _map = null;
                }

                // 몬스터 제거
                ObjectMgr.Instance.Clear();

                // 에셋 로드
                AddressableMgr.Instance.UnloadMap();
                await AddressableMgr.Instance.LoadAssetByMap(CurMap.MapId);

                // 맵 생성            
                if (DBMgr.Map_TB.MapList.TryGetValue(CurMap.MapId, out var mapData) == false)
                {
                    Debug.LogError("Not Found Map : " + CurMap.MapId);
                    return;
                }
                var prefab = AddressableMgr.Instance.GetMapAsset<GameObject>(mapData.Prefab);
                _map = Instantiate(prefab, Vector3.zero, Quaternion.identity);
                if (_map.TryGetComponent<Grid>(out _grid) == false)
                {
                    Debug.LogError("grid component null error");
                }
                CurMap.SetPotalTile();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                _isChangeMap = false;
            }           
        }

        // 맵 데이터 셋팅
        private void SetMapData(int mapId)
        {
            if (CurMap != null && mapId == CurMap.MapId)
                return;

            if (_mapData.TryGetValue(mapId, out CurMap) == false)
            {
                CurMap = new MapData(mapId);
                _mapData.Add(mapId, CurMap);
            }
        }
        
        public Vector3 GetCelltoWorld(Vector3Int cellPos)
        {
            if (_grid == null)
            {
                Debug.LogError("_grid is null");
                return default;
            }

            return _grid.CellToWorld(cellPos);
        }      
        
        public List<Vector3Int> GetPath(Vector3Int startCell, Vector3Int _destCell)
        {
            return _aStar.FindPath(startCell, _destCell);
        }

        public Vector3Int GetRandomPos()
        {
            Vector3Int pos;
            do
            {
                pos = SceneMgr.Instance.CurMap.RandomPos();
            }
            while (ObjectMgr.Instance.Find(pos) != null);

            return pos;
        }

    }

    public class MapData
    {        
        public int MapId { get; private set; }
        public MapListData mapListData
        {
            get
            {
                if (DBMgr.Map_TB.MapList.TryGetValue(MapId, out MapListData mapListData) == false)
                {
                    Debug.LogError($"MapListData error : {mapListData}");
                    mapListData = new();
                }

                return mapListData;
            }            
        }
        private Dictionary<Vector3Int, TileData> _interactTiles = new(); // 상호작용 타일
        private int[,] _collision; // 충돌 체크
        private int _minX, _maxX, _minY, _maxY;

        public MapData(int mapId)
        {
            MapId = mapId;
            Init();
        }

        public async void Init()
        {
            SetInteractData(MapId);
            await LeadCollision(MapId);
        }

        public Vector3Int RandomPos()
        {
            Vector3Int cellPos;

            do
            {
                cellPos = new Vector3Int()
                {
                    x = UnityEngine.Random.Range(_minX, _maxX),
                    y = UnityEngine.Random.Range(_minY, _maxY)
                };

            } while (CanGo(cellPos) == false);

            return cellPos;
        }

        // 충돌 체크
        public bool CanGo(Vector3Int cellPos)
        {
            if (cellPos.x < _minX || cellPos.x >= _maxX)
                return false;
            if (cellPos.y < _minY || cellPos.y >= _maxY)
                return false;

            bool canGo = _collision[_maxY - cellPos.y - 1, cellPos.x - _minX] != 1;
            return canGo;
        }

        // 상호작용 체크
        public bool CanInteract(Vector3Int cellPos)
        {
            if (_interactTiles.TryGetValue(cellPos, out var tileData))
            {
                tileData.Interact();
                return true;
            }

            return false;
        }

        // 포탈 색 입히기
        public void SetPotalTile()
        {
            Tilemap tm = SceneMgr.Instance.CurGrid.transform.GetChild(2).GetComponent<Tilemap>();
            TileBase potalTexture = AddressableMgr.Instance.GetAsset<TileBase>("Potal");

            foreach (var potal in _interactTiles)
            {
                tm.SetTile(potal.Key, potalTexture);
            }
        }

        // 상호작용 데이터 셋팅
        private void SetInteractData(int mapId)
        {
            if (DBMgr.Map_TB.MapList.TryGetValue(mapId, out MapListData mapList) == false)
            {
                Debug.LogError("Map_TB MapList error : " + mapId);
                return;
            }

            // 포탈
            foreach (var potal in DBMgr.Map_TB.PotalList.Values)
            {
                if (potal.MapIdx == mapId)
                {
                    Vector3Int pos = new Vector3Int(potal.PosX, potal.PosY, 0);                    
                    _interactTiles.Add(pos, new Potal(potal.Idx));
                }
            }
        }

        // 맵 범위, 충돌 확인
        private async Task LeadCollision(int mapId)
        {
            // Collision 파일
            string key = string.Format("MapCollision_{0}", mapId);
            var handle = Addressables.LoadAssetAsync<TextAsset>(key);

            TextAsset txt = await handle.Task;
            StringReader reader = new StringReader(txt.text);

            _minX = int.Parse(reader.ReadLine());
            _maxX = int.Parse(reader.ReadLine());
            _minY = int.Parse(reader.ReadLine());
            _maxY = int.Parse(reader.ReadLine());

            // 맵 크기
            int sizeX = _maxX - _minX;
            int sizeY = _maxY - _minY;

            _collision = new int[sizeY, sizeX];

            for (int y = 0; y < sizeY; y++)
            {
                string line = reader.ReadLine();
                for (int x = 0; x < sizeX; x++)
                {
                    if (int.TryParse(line[x].ToString(), out int num))
                        _collision[y, x] = num;
                    else
                        Debug.LogError($"not int {line[x]}");
                }
            }

            Addressables.Release(handle);
        }
    }

    public class TileData
    {
        public TileType Type;

        public enum TileType
        {
            None,
            Potal,

        }

        public virtual void Interact()
        {

        }
    }

    public class Potal: TileData
    {
        private int _movePotalIdx;
        private string _sceneName;
        private Vector3Int _spwanPos;
        private int _moveMapIdx;

        public Potal(int potalIdx)
        {
            Type = TileType.Potal;
            Init(potalIdx);
        }

        public void Init(int potalIdx)
        {
            if (DBMgr.Map_TB.PotalList.TryGetValue(potalIdx, out var potal))
            {
                _movePotalIdx = potal.MovePotal;
            }

            if (DBMgr.Map_TB.PotalList.TryGetValue(_movePotalIdx, out var movePotal))
            {
                _spwanPos = new Vector3Int(movePotal.PosX, movePotal.PosY);
            }

            if (DBMgr.Map_TB.MapList.TryGetValue(movePotal.MapIdx, out var map))
            {
                _moveMapIdx = map.Idx;
                _sceneName = map.Scene;
            }


        }

        public override void Interact()
        {
            Debug.Log("포탈!!!!! : " + _sceneName + " : " + _moveMapIdx);

            if (DBMgr.Map_TB.MapList.TryGetValue(SceneMgr.Instance.CurMap.MapId, out var map))
            {
                // 맵 데이터 교체
                SceneMgr.Instance.SpwanPos = _spwanPos;

                // 씬 교체
                SceneMgr.Instance.LoadMap(_moveMapIdx);
            }
        }
    }
}