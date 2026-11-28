using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Pickup : SaveDataObject
    {
        private PickupType m_type;
        private bool m_hasBeenPickedUp;
        private ushort m_value;
        private uint m_objectIndex;

        [SaveDataPropertyName("RegenerationTime")]
        private uint m_timer;

        private short m_modelIndex;
        private short m_poolIndex;
        private Vector3 m_position;

        public Pickup()
        {
            m_poolIndex = 1;
            m_position = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_type = (PickupType) buf.ReadByte();
            m_hasBeenPickedUp = buf.ReadBool();
            m_value = buf.ReadUInt16();
            m_objectIndex = buf.ReadUInt32();
            m_timer = buf.ReadUInt32();
            m_modelIndex = buf.ReadInt16();
            m_poolIndex = buf.ReadInt16();
            m_position = buf.ReadStruct<Vector3>();

            Debug.Assert(buf.Offset == SizeOf<Pickup>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write((byte) m_type);
            buf.Write(m_hasBeenPickedUp);
            buf.Write(m_value);
            buf.Write(m_objectIndex);
            buf.Write(m_timer);
            buf.Write(m_modelIndex);
            buf.Write(m_poolIndex);
            buf.Write(m_position);

            Debug.Assert(buf.Offset == SizeOf<Pickup>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x1C;
        }
    }

    public enum PickupType
    {
        None,
        InShop,
        OnStreet,
        Once,
        OnceTimeout,
        Collectible1,
        InShopOutOfStock,
        Money,
        MineInactive,
        MineArmed,
        NauticalMineInactive,
        NauticalMineArmed,
        FloatingPackage,
        FloatingPackageFloating,
        OnStreetSlow
    }
}
