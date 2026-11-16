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

        public int Index
        {
            get { return m_index; }
            set { m_index = value; OnPropertyChanged(); }
        }

        public int PedIndex
        {
            get { return m_pedIndex; }
            set { m_pedIndex = value; OnPropertyChanged(); }
        }

        public Collective()
        {
            Index = -1;
            PedIndex = 0;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            Index = buf.ReadInt32();
            PedIndex = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write(Index);
            buf.Write(PedIndex);
        }

        protected override int GetSize(SerializationParams p)
        {
            return sizeof(int) + sizeof(int);
        }
    }
}
