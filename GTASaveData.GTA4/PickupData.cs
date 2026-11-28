using GTASaveData.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.GTA4
{
    [SaveData]
    public partial class PickupData : Block,
        IEnumerable<Pickup>
    {
        public const int MaxNumPickups = 650;

        private int m_numPickups;
        private ObservableArray<Pickup> m_Pickups;
        private byte m_weaponPickupMessagesRemaining;
        private int m_unknown;

        public PickupData()
        {
            m_Pickups = ArrayHelper.CreateArray<Pickup>(MaxNumPickups);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            BlockHeader head = ReadBlockHeader(buf);
            buf.Mark();

            m_numPickups = buf.ReadInt32();
            m_Pickups = buf.ReadArray<Pickup>(MaxNumPickups);
            m_weaponPickupMessagesRemaining = buf.ReadByte();
            m_unknown = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<PickupData>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_numPickups);
            buf.Write(m_Pickups, MaxNumPickups);
            buf.Write(m_weaponPickupMessagesRemaining);
            buf.Write(m_unknown);

            Debug.Assert(buf.Offset == SizeOf<PickupData>());
        }

        protected override int GetSize(SerializationParams p)
        {
            return 0xD551;  // TODO: calculate this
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
