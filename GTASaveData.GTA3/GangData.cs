using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class GangData : TaggedBlock<GangData>, IEnumerable<Gang>
    {
        public const int MaxNumGangs = 9;

        protected override string BlockTag => "GNG";

        private ObservableArray<Gang> m_gangs;

        public Gang GetGang(int gangIndex)
        {
            return this[gangIndex];
        }

        public Gang GetGang(GangType g)
        {
            return this[g];
        }

        public Gang this[int gangIndex]
        {
            get => Gangs[gangIndex];
        }

        public Gang this[GangType g]
        {
            get => Gangs[(int) g];
        }

        public GangData()
        {
            m_gangs = ArrayHelper.CreateArray<Gang>(MaxNumGangs);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = ReadBlockHeader(buf);

            m_gangs = buf.ReadArray<Gang>(MaxNumGangs);

            VerifyBlockSize(buf, size);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            WriteBlockHeader(buf);
            buf.Write(m_gangs, MaxNumGangs);

            Debug.Assert(buf.Offset == SizeOf<GangData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x98;
        }

        public IEnumerator<Gang> GetEnumerator()
        {
            return Gangs.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public enum GangType
    {
        Mafia,
        Triads,
        Diablos,
        Yakuza,
        Yardies,
        Cartel,
        Hoods,
        Gang8,
        Gang9
    }
}
