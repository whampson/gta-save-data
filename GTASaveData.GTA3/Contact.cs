namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Contact : SaveDataObject
    {
        private int m_onAMissionFlag;
        private int m_baseBriefId;

        public int OnAMissionFlag
        {
            get { return m_onAMissionFlag; }
            set { m_onAMissionFlag = value; OnPropertyChanged(); }
        }

        public int BaseBriefId
        {
            get { return m_baseBriefId; }
            set { m_baseBriefId = value; OnPropertyChanged(); }
        }

        public Contact()
        { }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            OnAMissionFlag = buf.ReadInt32();
            BaseBriefId = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(OnAMissionFlag);
            buf.Write(BaseBriefId);
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 8;
        }
    }
}
