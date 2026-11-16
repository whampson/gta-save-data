namespace GTASaveData.Types
{
    /// <summary>
    /// Represents an object that should be invisible in the game.
    /// </summary>
    [SaveData]
    public partial class InvisibleObject : SaveDataObject
    {
        private EntityClassType m_type;
        private int m_handle;

        /// <summary>
        /// Entity class type. Controls which entity pool the <see cref="InvisibleObject"/>
        /// goes into when the game is loaded.
        /// </summary>
        public EntityClassType Type
        {
            get { return m_type; }
            set { m_type = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Entity handle; pool index + 1.
        /// </summary>
        public int Handle
        {
            get { return m_handle; }
            set { m_handle = value; OnPropertyChanged(); }
        }

        public InvisibleObject()
        { }

        /// <summary>
        /// Gets a value indicating whether this invisible object is valid.
        /// </summary>
        public bool IsUsed()
        {
            return Handle != 0;
        }

        /// <summary>
        /// Invalidates this invisible object.
        /// </summary>
        public void Clear()
        {
            Type = EntityClassType.None;
            Handle = 0;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            Type = (EntityClassType) buf.ReadInt32();
            Handle = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write((int) Type);
            buf.Write(Handle);
        }

        protected override int GetSize(SerializationParams p)
        {
            return sizeof(int)
                + sizeof(int);
        }
    }
}
