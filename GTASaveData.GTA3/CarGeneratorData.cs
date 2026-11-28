using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class CarGeneratorData : SaveDataObject,
        IEnumerable<CarGenerator>
    {
        public const int MaxNumCarGenerators = 160;

        private const int CarGeneratorDataSize = 12;
        private const int CarGeneratorArraySize = 0x2D00;

        private int m_numberOfCarGenerators;

        [SaveDataPropertyName("NumberOfEnabledCarGenerators")]
        private int m_currentActiveCount;

        private byte m_processCounter;
        private byte m_generateEvenIfPlayerIsCloseCounter;

        [SaveDataPropertyName("CarGenerators")]
        private ObservableArray<CarGenerator> m_carGeneratorArray;

        public CarGeneratorData()
        {
            m_carGeneratorArray = ArrayHelper.CreateArray<CarGenerator>(MaxNumCarGenerators);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "CGN");

            int infoSize = buf.ReadInt32();
            Debug.Assert(infoSize == CarGeneratorDataSize);
            m_numberOfCarGenerators = buf.ReadInt32();
            m_currentActiveCount = buf.ReadInt32();
            m_processCounter = buf.ReadByte();
            m_generateEvenIfPlayerIsCloseCounter = buf.ReadByte();
            buf.ReadInt16();
            int carGensSize = buf.ReadInt32();
            Debug.Assert(carGensSize == CarGeneratorArraySize);
            m_carGeneratorArray = buf.ReadArray<CarGenerator>(MaxNumCarGenerators);

            Debug.Assert(buf.Offset == SizeOf<CarGeneratorData>());
            Debug.Assert(size == SizeOf<CarGeneratorData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "CGN", SizeOf<CarGeneratorData>() - SaveHelper.BlockHeaderSize);

            buf.Write(CarGeneratorDataSize);
            buf.Write(m_numberOfCarGenerators);
            buf.Write(m_currentActiveCount);
            buf.Write(m_processCounter);
            buf.Write(m_generateEvenIfPlayerIsCloseCounter);
            buf.Write((short) 0);
            buf.Write(CarGeneratorArraySize);
            buf.Write(m_carGeneratorArray, MaxNumCarGenerators);

            Debug.Assert(buf.Offset == SizeOf<CarGeneratorData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x2D1C;
        }

        public IEnumerator<CarGenerator> GetEnumerator()
        {
            return CarGenerators.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
