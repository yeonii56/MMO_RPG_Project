using UnityEngine;

public class CharaSkill
{
    private int _idx;  // player = 0;
    private SkillData _skillData;
    public SkillData SkillData
    {
        get
        {
            if (_skillData != null)
                return _skillData;

            if (DBMgr.Map_TB.Skill.TryGetValue(_idx, out _skillData) == false)
            {
                _idx = 10101; // 기본 값
                if (DBMgr.Map_TB.Skill.TryGetValue(_idx, out _skillData) == false)
                {
                    Debug.LogError($"Not Found Map_TB SkillData: {_idx}");
                    return null;
                }
            }

            return _skillData;
        }
    }

    public CharaSkill(int id)
    {
        _idx = id;
    }
}
