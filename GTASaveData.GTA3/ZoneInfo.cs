using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class ZoneInfo : SaveDataObject
    {
        public const int CarThresholdCapacity = 6;
        public const int GangDensityCapacity = 9;

        private short m_carDensity;
        private ObservableArray<short> m_carThreshold;
        private short m_copCarDensity;
        private ObservableArray<short> m_gangCarDensity;
        private short m_pedDensity;
        private short m_copPedDensity;
        private ObservableArray<short> m_gangPedDensity;
        private short m_pedGroup;

        public ZoneInfo()
        {
            m_carThreshold = ArrayHelper.CreateArray<short>(CarThresholdCapacity);
            m_gangCarDensity = ArrayHelper.CreateArray<short>(GangDensityCapacity);
            m_gangPedDensity = ArrayHelper.CreateArray<short>(GangDensityCapacity);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_carDensity = buf.ReadInt16();
            m_carThreshold = buf.ReadArray<short>(CarThresholdCapacity);
            m_copCarDensity = buf.ReadInt16();
            m_gangCarDensity = buf.ReadArray<short>(GangDensityCapacity);
            m_pedDensity = buf.ReadInt16();
            m_copPedDensity = buf.ReadInt16();
            m_gangPedDensity = buf.ReadArray<short>(GangDensityCapacity);
            m_pedGroup = buf.ReadInt16();

            Debug.Assert(buf.Offset == SizeOf<ZoneInfo>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_carDensity);
            buf.Write(m_carThreshold, CarThresholdCapacity);
            buf.Write(m_copCarDensity);
            buf.Write(m_gangCarDensity, GangDensityCapacity);
            buf.Write(m_pedDensity);
            buf.Write(m_copPedDensity);
            buf.Write(m_gangPedDensity, GangDensityCapacity);
            buf.Write(m_pedGroup);

            Debug.Assert(buf.Offset == SizeOf<ZoneInfo>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 58;      // not aligned
        }
    }
}