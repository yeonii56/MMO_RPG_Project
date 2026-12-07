using UnityEngine;

namespace Data
{
    public class ItemInfo : MonoBehaviour
    {
        public ItemData ItemData {  get; private set; }
        public int Idx { get; private set; }
        public int Cnt { get; private set;  }
        public int EquipIdx { get; private set; }  // 장착 위치 (1~5), 장착X (0)
    }

    public class ItemData
    {
        public int Idx { get; private set; }
        public string Name { get; private set; }
        public string Icon { get; private set; }
    }
}
