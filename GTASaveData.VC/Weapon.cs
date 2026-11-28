using GTASaveData.Interfaces;
using System;
using System.Diagnostics;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class Weapon : SaveDataObject
    {
        private WeaponType m_type;
        private WeaponState m_state;
        private uint m_ammoInClip;
        private uint m_ammoTotal;
        private uint m_timer;
        private bool m_unknown;

        public Weapon()
        { }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            m_type = (WeaponType) buf.ReadInt32();
            m_state = (WeaponState) buf.ReadInt32();
            m_ammoInClip = buf.ReadUInt32();
            m_ammoTotal = buf.ReadUInt32();
            m_timer = buf.ReadUInt32();
            if (!p.IsPS2)
            {
                // TODO: confirm this is !PS2
                m_unknown = buf.ReadBool();
                buf.ReadBytes(3);
            }

            Debug.Assert(buf.Offset == SizeOf<Weapon>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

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
            var p = (VCSaveParams) prm;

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
        BrassKnuckles,
        ScrewDriver,
        GolfClub,
        NightStick,
        Knife,
        BaseballBat,
        Hammer,
        Cleaver,
        Machete,
        Katana,
        Chainsaw,
        Grenade,
        DetonatorGrenade,
        TearGas,
        Molotov,
        Rocket,
        Colt45,
        Python,
        Shotgun,
        Spas12Shotgun,
        StubbyShotgun,
        Tec9,
        Uzi,
        Mac10,
        MP5,
        M4,
        Ruger,
        SniperRifle,
        LaserScopeSniperRifle,
        RocketLauncher,
        FlameThrower,
        M60,
        MiniGun,
        Detonator,
        HeliCannon,
        Camera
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