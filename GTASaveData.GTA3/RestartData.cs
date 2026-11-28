using System;
using System.Diagnostics;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class RestartData : SaveDataObject
    {
        public const int MaxNumWastedRestarts = 8;
        public const int MaxNumBustedRestarts = 8;

        private ObservableArray<RestartPoint> m_wastedRestartPoints;
        private ObservableArray<RestartPoint> m_bustedRestartPoints;
        private short m_numberOfWastedRestartPoints;
        private short m_numberOfBustedRestartPoints;
        private bool m_overrideNextRestart;
        private RestartPoint m_overrideRestartPoint;
        private bool m_fadeInAfterNextDeath;
        private bool m_fadeInAfterNextArrest;
        private Level m_overrideHospitalLevel;
        private Level m_overridePoliceStationLevel;

        public RestartData()
        {
            m_wastedRestartPoints = ArrayHelper.CreateArray<RestartPoint>(MaxNumWastedRestarts);
            m_bustedRestartPoints = ArrayHelper.CreateArray<RestartPoint>(MaxNumBustedRestarts);
            m_overrideRestartPoint = new RestartPoint();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "RST");

            m_wastedRestartPoints = buf.ReadArray<RestartPoint>(MaxNumWastedRestarts);
            m_bustedRestartPoints = buf.ReadArray<RestartPoint>(MaxNumBustedRestarts);
            m_numberOfWastedRestartPoints = buf.ReadInt16();
            m_numberOfBustedRestartPoints = buf.ReadInt16();
            m_overrideNextRestart = buf.ReadBool();
            buf.ReadBytes(3);
            m_overrideRestartPoint = buf.ReadObject<RestartPoint>();
            m_fadeInAfterNextDeath = buf.ReadBool();
            m_fadeInAfterNextArrest = buf.ReadBool();
            m_overrideHospitalLevel = (Level) buf.ReadByte();
            m_overridePoliceStationLevel = (Level) buf.ReadByte();

            Debug.Assert(buf.Offset == size + SaveHelper.BlockHeaderSize);
            Debug.Assert(size == SizeOf<RestartData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "RST", SizeOf<RestartData>() - SaveHelper.BlockHeaderSize);

            buf.Write(m_wastedRestartPoints, MaxNumWastedRestarts);
            buf.Write(m_bustedRestartPoints, MaxNumBustedRestarts);
            buf.Write(m_numberOfWastedRestartPoints);
            buf.Write(m_numberOfBustedRestartPoints);
            buf.Write(m_overrideNextRestart);
            buf.Write(new byte[3]);
            buf.Write(m_overrideRestartPoint);
            buf.Write(m_fadeInAfterNextDeath);
            buf.Write(m_fadeInAfterNextArrest);
            buf.Write((byte) m_overrideHospitalLevel);
            buf.Write((byte) m_overridePoliceStationLevel);

            Debug.Assert(buf.Offset == SizeOf<RestartData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x124;
        }
    }
}
