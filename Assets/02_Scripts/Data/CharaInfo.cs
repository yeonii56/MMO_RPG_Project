using System;

namespace Data
{
    public class CharaInfo
    {
        public CharaData CharaData { get; private set; } = new();
        public CharaStat CharaStat { get; private set; } = new();
        public string Name { get; private set; } = "연지렁이";
        public event Action OnHpChanged;

        public void Set(CharaInfo info)
        {
            CharaData = info.CharaData;
            CharaStat = info.CharaStat;
            Name = info.Name;
            OnHpChanged?.Invoke();
        }

        public void Reset()
        {
            CharaStat = new CharaStat();
        }

        public void OnDamaged(float damage)
        {
            CharaStat.OnDamaged(damage);
            OnHpChanged();
        }
    }

    public class CharaStat
    {
        public float HP { get; private set; } = 100f;
        public float MP { get; private set; } = 100f;
        public float EXP { get; private set; } = 0f;
        public int LV { get; private set; } = 1;
        public int MaxItemCnt { get; private set; } = 12;

        // 서버에 데미지 전송하는걸로 변경 필요
        public void OnDamaged(float damage)
        {
            HP -= damage;
        }
    }

    // DbMgr 로 옮기기
    public class CharaData
    {
        public string Icon { get; private set; } = "PlayerIcon";
        public float MaxHP { get; private set; } = 100f;
        public float MaxMP { get; private set; } = 100f;
        public float MaxEXP { get; private set; } = 100f;
    }
}
