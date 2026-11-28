namespace GTASaveData.Types
{
    /// <summary>
    /// Unused data structure in some GTA save files.
    /// </summary>
    [SaveData]
    public partial class Collective : SaveDataObject
    {
        private int m_index;
        private int m_pedIndex;

        public Collective()
        {
            m_index = -1;
            m_pedIndex = 0;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            m_index = buf.ReadInt32();
            m_pedIndex = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write(m_index);
            buf.Write(m_pedIndex);
        }

        protected override int GetSize(SerializationParams p)
        {
            return sizeof(int) + sizeof(int);
        }
    }
}
