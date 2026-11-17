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

        public WeaponType Type
        {
            get { return m_type; }
            set { m_type = value; OnPropertyChanged(); }
        }

        public WeaponState State
        {
            get { return m_state; }
            set { m_state = value; OnPropertyChanged(); }
        }

        public uint AmmoInClip
        {
            get { return m_ammoInClip; }
            set { m_ammoInClip = value; OnPropertyChanged(); }
        }

        public uint AmmoTotal
        {
            get { return m_ammoTotal; }
            set { m_ammoTotal = value; OnPropertyChanged(); }
        }

        public uint Timer
        {
            get { return m_timer; }
            set { m_timer = value; OnPropertyChanged(); }
        }

        public bool Unknown
        {
            get { return m_unknown; }
            set { m_unknown = value; OnPropertyChanged(); }
        }

        public Weapon()
        { }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            Type = (WeaponType) buf.ReadInt32();
            State = (WeaponState) buf.ReadInt32();
            AmmoInClip = buf.ReadUInt32();
            AmmoTotal = buf.ReadUInt32();
            Timer = buf.ReadUInt32();
            if (!p.IsPS2)
            {
                // TODO: confirm this is !PS2
                Unknown = buf.ReadBool();
                buf.ReadBytes(3);
            }

            Debug.Assert(buf.Offset == SizeOf<Weapon>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            buf.Write((uint) Type);
            buf.Write((uint) State);
            buf.Write(AmmoInClip);
            buf.Write(AmmoTotal);
            buf.Write(Timer);
            if (!p.IsPS2)
            {
                buf.Write(Unknown);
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