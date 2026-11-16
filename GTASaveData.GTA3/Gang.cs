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

        public int VehicleModel
        {
            get { return m_vehicleModel; }
            set { m_vehicleModel = value; OnPropertyChanged(); }
        }

        public sbyte PedModelOverride
        {
            get { return m_pedModelOverride; }
            set { m_pedModelOverride = value; OnPropertyChanged(); }
        }

        public WeaponType Weapon1
        {
            get { return m_weapon1; }
            set { m_weapon1 = value; OnPropertyChanged(); }
        }

        public WeaponType Weapon2
        {
            get { return m_weapon2; }
            set { m_weapon2 = value; OnPropertyChanged(); }
        }

        public Gang()
        {
            VehicleModel = -1;
            PedModelOverride = -1;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            VehicleModel = buf.ReadInt32();
            PedModelOverride = buf.ReadSByte();
            buf.Align4();
            Weapon1 = (WeaponType) buf.ReadInt32();
            Weapon2 = (WeaponType) buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<Gang>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(VehicleModel);
            buf.Write(PedModelOverride);
            buf.Align4();
            buf.Write((int) Weapon1);
            buf.Write((int) Weapon2);

            Debug.Assert(buf.Offset == SizeOf<Gang>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 16;
        }
    }
}
