namespace GTASaveData.Types
{
    /// <summary>
    /// Represents an object that should be invisible in the game.
    /// </summary>
    [SaveData]
    public partial class InvisibleObject : SaveDataObject
    {
        /// <summary>
        /// Entity class type. Controls which entity pool the <see cref="InvisibleObject"/>
        /// goes into when the game is loaded.
        /// </summary>
        private EntityClassType m_type;

        /// <summary>
        /// Entity handle; pool index + 1.
        /// </summary>
        private int m_handle;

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
            m_type = (EntityClassType) buf.ReadInt32();
            m_handle = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write((int) m_type);
            buf.Write(m_handle);
        }

        protected override int GetSize(SerializationParams p)
        {
            return sizeof(int)
                + sizeof(int);
        }
    }
}
