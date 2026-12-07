using UnityEngine;

namespace Data
{
    public class CharaInfo : MonoBehaviour
    {
        public CharaData CharaData { get; private set; } = new();
        public string Name { get; private set; } = "연지렁이";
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
