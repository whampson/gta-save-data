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

        public ObservableArray<RestartPoint> WastedRestartPoints
        {
            get { return m_wastedRestartPoints; }
            set { m_wastedRestartPoints = value; OnPropertyChanged(); }
        }

        public ObservableArray<RestartPoint> BustedRestartPoints
        {
            get { return m_bustedRestartPoints; }
            set { m_bustedRestartPoints = value; OnPropertyChanged(); }
        }

        public short NumberOfWastedRestartPoints
        {
            get { return m_numberOfWastedRestartPoints; }
            set { m_numberOfWastedRestartPoints = value; OnPropertyChanged(); }
        }

        public short NumberOfBustedRestartPoints
        {
            get { return m_numberOfBustedRestartPoints; }
            set { m_numberOfBustedRestartPoints = value; OnPropertyChanged(); }
        }

        public bool OverrideNextRestart
        {
            get { return m_overrideNextRestart; }
            set { m_overrideNextRestart = value; OnPropertyChanged(); }
        }

        public RestartPoint OverrideRestartPoint
        {
            get { return m_overrideRestartPoint; }
            set { m_overrideRestartPoint = value; OnPropertyChanged(); }
        }

        public bool FadeInAfterNextDeath
        {
            get { return m_fadeInAfterNextDeath; }
            set { m_fadeInAfterNextDeath = value; OnPropertyChanged(); }
        }

        public bool FadeInAfterNextArrest
        {
            get { return m_fadeInAfterNextArrest; }
            set { m_fadeInAfterNextArrest = value; OnPropertyChanged(); }
        }

        public Level OverrideHospitalLevel
        {
            get { return m_overrideHospitalLevel; }
            set { m_overrideHospitalLevel = value; OnPropertyChanged(); }
        }

        public Level OverridePoliceStationLevel
        {
            get { return m_overridePoliceStationLevel; }
            set { m_overridePoliceStationLevel = value; OnPropertyChanged(); }
        }

        public RestartData()
        {
            WastedRestartPoints = ArrayHelper.CreateArray<RestartPoint>(MaxNumWastedRestarts);
            BustedRestartPoints = ArrayHelper.CreateArray<RestartPoint>(MaxNumBustedRestarts);
            OverrideRestartPoint = new RestartPoint();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "RST");

            WastedRestartPoints = buf.ReadArray<RestartPoint>(MaxNumWastedRestarts);
            BustedRestartPoints = buf.ReadArray<RestartPoint>(MaxNumBustedRestarts);
            NumberOfWastedRestartPoints = buf.ReadInt16();
            NumberOfBustedRestartPoints = buf.ReadInt16();
            OverrideNextRestart = buf.ReadBool();
            buf.ReadBytes(3);
            OverrideRestartPoint = buf.ReadObject<RestartPoint>();
            FadeInAfterNextDeath = buf.ReadBool();
            FadeInAfterNextArrest = buf.ReadBool();
            OverrideHospitalLevel = (Level) buf.ReadByte();
            OverridePoliceStationLevel = (Level) buf.ReadByte();

            Debug.Assert(buf.Offset == size + SaveHelper.BlockHeaderSize);
            Debug.Assert(size == SizeOf<RestartData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "RST", SizeOf<RestartData>() - SaveHelper.BlockHeaderSize);

            buf.Write(WastedRestartPoints, MaxNumWastedRestarts);
            buf.Write(BustedRestartPoints, MaxNumBustedRestarts);
            buf.Write(NumberOfWastedRestartPoints);
            buf.Write(NumberOfBustedRestartPoints);
            buf.Write(OverrideNextRestart);
            buf.Write(new byte[3]);
            buf.Write(OverrideRestartPoint);
            buf.Write(FadeInAfterNextDeath);
            buf.Write(FadeInAfterNextArrest);
            buf.Write((byte) OverrideHospitalLevel);
            buf.Write((byte) OverridePoliceStationLevel);

            Debug.Assert(buf.Offset == SizeOf<RestartData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x124;
        }
    }
}
