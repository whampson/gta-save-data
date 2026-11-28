namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Contact : SaveDataObject
    {
        private int m_onAMissionFlag;
        private int m_baseBriefId;

        public Contact()
        { }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_onAMissionFlag = buf.ReadInt32();
            m_baseBriefId = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_onAMissionFlag);
            buf.Write(m_baseBriefId);
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 8;
        }
    }
}
