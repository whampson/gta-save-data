using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class CraneData : SaveDataObject,
        IEnumerable<Crane>
    {
        public const int MaxNumCranes = 8;

        private int m_numCranes;
        private CollectCarsMilitaryCrane m_carsCollectedMilitaryCrane;
        private ObservableArray<Crane> m_cranes;

        public CraneData()
        {
            m_cranes = ArrayHelper.CreateArray<Crane>(MaxNumCranes);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_numCranes = buf.ReadInt32();
            m_carsCollectedMilitaryCrane = (CollectCarsMilitaryCrane) buf.ReadInt32();
            m_cranes = buf.ReadArray<Crane>(MaxNumCranes);

            Debug.Assert(buf.Offset == SizeOf<CraneData>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_numCranes);
            buf.Write((int) m_carsCollectedMilitaryCrane);
            buf.Write(m_cranes, MaxNumCranes);

            Debug.Assert(buf.Offset == SizeOf<CraneData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x408;
        }

        public IEnumerator<Crane> GetEnumerator()
        {
            return Cranes.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public enum CraneState
    {
        Idle,
        GoingTowardsTarget,
        LiftingTarget,
        GoingTowardsTargetOnlyHeight,
        RotatingTarget,
        DroppingTarget
    }

    public enum CraneStatus
    {
        None,
        Activated,
        Deactivated
    }

    [Flags]
    public enum CollectCarsMilitaryCrane
    {
        Firetruck = (1 << 0),
        Ambulance = (1 << 1),
        Enforcer = (1 << 2),
        FbiCar = (1 << 3),
        Rhino = (1 << 4),
        BarracksOL = (1 << 5),
        Police = (1 << 6),
    }
}
