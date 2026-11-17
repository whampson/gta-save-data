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

        private ObservableArray<Pickup> m_pickUps;
        private short m_collectedPickupIndex;
        private ObservableArray<int> m_pickUpsCollected;

        public ObservableArray<Pickup> Pickups
        {
            get { return m_pickUps; }
            set { m_pickUps = value; OnPropertyChanged(); }
        }

        public short LastCollectedIndex
        {
            get { return m_collectedPickupIndex; }
            set { m_collectedPickupIndex = value; OnPropertyChanged(); }
        }

        public ObservableArray<int> PickupsCollected
        {
            get { return m_pickUpsCollected; }
            set { m_pickUpsCollected = value; OnPropertyChanged(); }
        }

        public PickupData()
        {
            Pickups = ArrayHelper.CreateArray<Pickup>(MaxNumPickups);
            PickupsCollected = ArrayHelper.CreateArray<int>(MaxNumCollectedPickups);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            Pickups = buf.ReadArray<Pickup>(MaxNumPickups);
            LastCollectedIndex = buf.ReadInt16();
            buf.ReadInt16();
            PickupsCollected = buf.ReadArray<int>(MaxNumCollectedPickups);

            Debug.Assert(buf.Offset == SizeOf<PickupData>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(Pickups, MaxNumPickups);
            buf.Write(LastCollectedIndex);
            buf.Write((short) 0);
            buf.Write(PickupsCollected, MaxNumCollectedPickups);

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
