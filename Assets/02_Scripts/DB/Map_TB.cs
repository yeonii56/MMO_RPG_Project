using System.Collections.Generic;

public class Map_TB
{
    public Dictionary<int, MapListData> MapList = new Dictionary<int, MapListData>();
    public Dictionary<int, PotalListData> PotalList = new Dictionary<int, PotalListData>();
    public Dictionary<int, MonsterData> Monster = new Dictionary<int, MonsterData>();
    public Dictionary<int, SkillData> Skill = new Dictionary<int, SkillData>();
}

public class MapListData
{
    public int Idx { get; init; }
    public string Prefab { get; init; }
    public string MapData { get; init; }
    public string Scene { get; init; }
}

public class PotalListData
{
    public int Idx { get; init; }
    public int PosX { get; init; }
    public int PosY { get; init; }
    public int MapIdx { get; init; }
    public int MovePotal { get; init; }
}

public class MonsterData
{
    public int Idx { get; init; }
    public string Prefab { get; init; }
    public int PosX { get; init; }
    public int PosY { get; init; }
    public int MapIdx { get; init; }
    public int Count { get; init; }
    public int Skill { get; init; }
    public float HP { get; init; }
}

public class SkillData
{
    public int Idx { get; init; }
    public int Range { get; init; }
    public float Duration { get; init; }
    public float Damage { get; init; }
}
