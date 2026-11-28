using System.Diagnostics;

namespace GTASaveData.Types
{
    /// <summary>
    /// Data structure containing building model swap info.
    /// </summary>
    [SaveData]
    public partial class BuildingSwap : SaveDataObject
    {
        /// <summary>
        /// Entity class type. Controls which entity pool the <see cref="BuildingSwap"/>
        /// goes into when loaded into the game.
        /// </summary>
        /// <remarks>
        /// Can be <see cref="EntityClassType.Treadable"/> or <see cref="EntityClassType.Building"/>.
        /// </remarks>
        private EntityClassType m_type;      // can be Treadable or Building

        /// <summary>
        /// Entity handle; pool index + 1.
        /// </summary>
        private int m_handle;

        /// <summary>
        /// New (current) building model index.
        /// </summary>
        private int m_newModel;

        /// <summary>
        /// Old building model index.
        /// </summary>
        private int m_oldModel;

        public BuildingSwap()
        {
            m_newModel = -1;
            m_oldModel = -1;
        }

        /// <summary>
        /// Gets a value indicating whether this building swap is valid.
        /// </summary>
        public bool IsUsed()
        {
            return Handle != 0;
        }

        /// <summary>
        /// Invalidates this building swap.
        /// </summary>
        public void Clear()
        {
            Type = EntityClassType.None;
            Handle = 0;
            OldModel = -1;
            NewModel = -1;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            m_type = (EntityClassType) buf.ReadInt32();
            m_handle = buf.ReadInt32();
            m_newModel = buf.ReadInt32();
            m_oldModel = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<BuildingSwap>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write((int) m_type);
            buf.Write(m_handle);
            buf.Write(m_newModel);
            buf.Write(m_oldModel);

            Debug.Assert(buf.Offset == SizeOf<BuildingSwap>());
        }

        protected override int GetSize(SerializationParams p)
        {
            return sizeof(int)
                + sizeof(int)
                + sizeof(int)
                + sizeof(int);
        }
    }

    public enum EntityClassType
    {
        None,

        /// <summary>CTreadable</summary>
        Treadable,

        /// <summary>CBuilding</summary>
        Building,

        /// <summary>CObject</summary>
        Object,

        /// <summary>CDummy</summary>
        Dummy
    }
}
