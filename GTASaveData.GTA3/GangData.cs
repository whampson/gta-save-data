using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using GTASaveData.Interfaces;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    public class GangData : SaveDataObject,
        IEquatable<GangData>, IDeepClonable<GangData>,
        IEnumerable<Gang>
    {
        public const int MaxNumGangs = 9;

        private ObservableArray<Gang> m_gangs;

        public ObservableArray<Gang> Gangs
        {
            get { return m_gangs; }
            set { m_gangs = value;OnPropertyChanged(); }
        }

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
            Gangs = ArrayHelper.CreateArray<Gang>(MaxNumGangs);
        }

        public GangData(GangData other)
        {
            Gangs = ArrayHelper.DeepClone(other.Gangs);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "GNG");

            Gangs = buf.ReadArray<Gang>(MaxNumGangs);

            Debug.Assert(buf.Offset == SizeOf<GangData>());
            Debug.Assert(size == SizeOf<GangData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "GNG", SizeOf<GangData>() - SaveHelper.BlockHeaderSize);
            buf.Write(Gangs, MaxNumGangs);

            Debug.Assert(buf.Offset == SizeOf<GangData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x98;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as GangData);
        }

        public bool Equals(GangData other)
        {
            if (other == null)
            {
                return false;
            }

            return Gangs.SequenceEqual(other.Gangs);
        }

        public GangData DeepClone()
        {
            return new GangData(this);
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
