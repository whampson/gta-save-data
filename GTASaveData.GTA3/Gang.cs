using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Gang : SaveDataObject
    {
        private int m_vehicleModel;
        private sbyte m_pedModelOverride;
        private WeaponType m_weapon1;
        private WeaponType m_weapon2;

        public Gang()
        {
            m_vehicleModel = -1;
            m_pedModelOverride = -1;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_vehicleModel = buf.ReadInt32();
            m_pedModelOverride = buf.ReadSByte();
            buf.Align4();
            m_weapon1 = (WeaponType) buf.ReadInt32();
            m_weapon2 = (WeaponType) buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<Gang>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_vehicleModel);
            buf.Write(m_pedModelOverride);
            buf.Align4();
            buf.Write((int) m_weapon1);
            buf.Write((int) m_weapon2);

            Debug.Assert(buf.Offset == SizeOf<Gang>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 16;
        }
    }
}
