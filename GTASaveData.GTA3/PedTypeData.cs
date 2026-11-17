using System;
using System.Diagnostics;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class PedTypeData : SaveDataObject
    {
        public const int NumPedTypes = 23;

        private ObservableArray<PedType> m_pedTypes;
        public ObservableArray<PedType> PedTypes
        {
            get { return m_pedTypes; }
            set { m_pedTypes = value; OnPropertyChanged(); }
        }

        public PedTypeData()
        {
            PedTypes = ArrayHelper.CreateArray<PedType>(NumPedTypes);
        }

        public PedType GetPedInfo(PedTypeId type)
        {
            return IsPedTypeValid(type) ? m_pedTypes[(int) type] : null;
        }

        public PedTypeFlags GetFlag(PedTypeId type)
        {
            return IsPedTypeValid(type) ? m_pedTypes[(int) type].Flag : 0;
        }

        public PedTypeFlags GetThreats(PedTypeId type)
        {
            return IsPedTypeValid(type) ? m_pedTypes[(int) type].Threats : 0;
        }

        public void SetThreat(PedTypeId type, PedTypeFlags threat)
        {
            if (IsPedTypeValid(type))
            {
                m_pedTypes[(int) type].Threats = threat;
            }
        }

        public void AddThreat(PedTypeId type, PedTypeFlags threat)
        {
            if (IsPedTypeValid(type))
            {
                m_pedTypes[(int) type].Threats |= threat;
            }
        }

        public void RemoveThreat(PedTypeId type, PedTypeFlags threat)
        {
            if (IsPedTypeValid(type))
            {
                m_pedTypes[(int) type].Threats &= ~threat;
            }
        }

        public bool IsThreat(PedTypeId type, PedTypeFlags threat)
        {
            return IsPedTypeValid(type) ? m_pedTypes[(int) type].Threats.HasFlag(threat) : false;
        }

        public PedTypeFlags GetAvoids(PedTypeId type)
        {
            return IsPedTypeValid(type) ? m_pedTypes[(int) type].Avoids : 0;
        }

        public void SetAvoid(PedTypeId type, PedTypeFlags avoid)
        {
            if (IsPedTypeValid(type))
            {
                m_pedTypes[(int) type].Avoids = avoid;
            }
        }

        public void AddAvoid(PedTypeId type, PedTypeFlags avoid)
        {
            if (IsPedTypeValid(type))
            {
                m_pedTypes[(int) type].Avoids |= avoid;
            }
        }

        public void RemoveAvoid(PedTypeId type, PedTypeFlags avoid)
        {
            if (IsPedTypeValid(type))
            {
                m_pedTypes[(int) type].Avoids &= ~avoid;
            }
        }

        public bool IsAvoid(PedTypeId type, PedTypeFlags threat)
        {
            return IsPedTypeValid(type) ? m_pedTypes[(int) type].Avoids.HasFlag(threat) : false;
        }

        private bool IsPedTypeValid(PedTypeId type)
        {
            return type >= PedTypeId.Player1 && type <= PedTypeId.Unused2;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "PTP");

            PedTypes = buf.ReadArray<PedType>(NumPedTypes);

            Debug.Assert(buf.Offset == SizeOf<PedTypeData>());
            Debug.Assert(size == SizeOf<PedTypeData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "PTP", SizeOf<PedTypeData>() - SaveHelper.BlockHeaderSize);

            buf.Write(PedTypes, NumPedTypes);

            Debug.Assert(buf.Offset == SizeOf<PedTypeData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x2E8;
        }
    }
}
