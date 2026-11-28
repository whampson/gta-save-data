using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class PickupData : SaveDataObject,
        IEnumerable<Pickup>
    {
        public const int MaxNumPickups = 336;
        public const int MaxNumCollectedPickups = 20;

        [SaveDataPropertyName("Pickups")]
        private ObservableArray<Pickup> m_pickUps;

        [SaveDataPropertyName("LastCollectedIndex")]
        private short m_collectedPickupIndex;

        [SaveDataPropertyName("PickupsCollected")]
        private ObservableArray<int> m_pickUpsCollected;

        public PickupData()
        {
            m_pickUps = ArrayHelper.CreateArray<Pickup>(MaxNumPickups);
            m_pickUpsCollected = ArrayHelper.CreateArray<int>(MaxNumCollectedPickups);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_pickUps = buf.ReadArray<Pickup>(MaxNumPickups);
            m_collectedPickupIndex = buf.ReadInt16();
            buf.ReadInt16();
            m_pickUpsCollected = buf.ReadArray<int>(MaxNumCollectedPickups);

            Debug.Assert(buf.Offset == SizeOf<PickupData>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_pickUps, MaxNumPickups);
            buf.Write(m_collectedPickupIndex);
            buf.Write((short) 0);
            buf.Write(m_pickUpsCollected, MaxNumCollectedPickups);

            Debug.Assert(buf.Offset == SizeOf<PickupData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x2514;
        }

        public IEnumerator<Pickup> GetEnumerator()
        {
            return Pickups.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
