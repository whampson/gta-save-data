using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Weapon : SaveDataObject
    {
        private WeaponType m_type;
        private WeaponState m_state;
        private int m_ammoInClip;
        private int m_ammoTotal;
        private uint m_timer;

        [SaveDataPropertyName("AddRotOffset")]
        private bool m_unknown;

        public Weapon()
        { }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            m_type = (WeaponType) buf.ReadInt32();
            m_state = (WeaponState) buf.ReadInt32();
            m_ammoInClip = buf.ReadInt32();
            m_ammoTotal = buf.ReadInt32();
            m_timer = buf.ReadUInt32();
            if (!p.IsPS2)
            {
                m_unknown = buf.ReadBool();
                buf.ReadBytes(3);
            }

            Debug.Assert(buf.Offset == SizeOf<Weapon>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            buf.Write((uint) m_type);
            buf.Write((uint) m_state);
            buf.Write(m_ammoInClip);
            buf.Write(m_ammoTotal);
            buf.Write(m_timer);
            if (!p.IsPS2)
            {
                buf.Write(m_unknown);
                buf.Write(new byte[3]);
            }

            Debug.Assert(buf.Offset == SizeOf<Weapon>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (p.IsPS2)
            {
                return 20;
            }

            return 24;
        }
    }

    public enum WeaponType
    {
        None,
        BaseballBat,
        Colt45,
        Uzi,
        Shotgun,
        AK47,
        M16,
        SniperRifle,
        RocketLauncher,
        Flamethrower,
        Molotov,
        Grenade,
        Detonator
    }

    public enum WeaponState
    {
        Ready,
        Firing,
        Reloading,
        OutOfAmmo,
        MeleeMadeContact
    }
}