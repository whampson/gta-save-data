using GTASaveData.Types;
using System;

namespace GTASaveData.GTA3
{
    [SaveData]
    public abstract partial class Vehicle : Entity
    {
        private VehicleType m_type;
        private short m_modelIndex;
        private int m_handle;
        private AutoPilot m_autoPilot;
        private byte m_color1;
        private byte m_color2;
        private short m_alarmState;
        private byte m_maxNumPassengers;
        private float m_field1D0h;
        private float m_field1D4h;
        private float m_field1D8h;
        private float m_field1DCh;
        private float m_steerAngle;
        private float m_gasPedal;
        private float m_brakePedal;
        private VehicleCreatedBy m_createdBy;
        private bool m_isLawEnforcer;
        private bool m_isLockedByScript;
        private bool m_isEngineOn;
        private bool m_isHandbrakeOn;
        private bool m_lightsOn;
        private bool m_hasFreebies;
        private float m_health;
        private byte m_currentGear;
        private float m_changeGearTime;
        private uint m_timeOfDeath;
        private short m_bombTimer;
        private CarLock m_doorLock;

        public VehicleType Type
        {
            get { return m_type; }
            private set { m_type = value; OnPropertyChanged(); }
        }

        public static Vehicle Create(int model, VehicleType type = VehicleType.Car)
        {
            switch (type)
            {
                case VehicleType.Car:
                    return new Automobile((short) model);
                case VehicleType.Boat:
                    return new Boat((short) model);
                default:
                    throw new InvalidOperationException(string.Format(Strings.Error_InvalidOperation_InvalidVehicleType, (int) type));
            }
        }

        public static Vehicle CreateDefault(VehicleType type = VehicleType.Car)
        {
            return Create(0, type);
        }

        public Vehicle(VehicleType type, short model, int handle)
            : base()
        {
            m_type = type;
            m_modelIndex = model;
            m_handle = handle;
            EntityType = EntityType.Vehicle;
            EntityFlags |= EntityFlags.UsesCollision | EntityFlags.UseCollisionRecords | EntityFlags.IsInSafePosition;
            m_health = 1000;
            m_isEngineOn = true;
            m_hasFreebies = true;
            m_autoPilot = new AutoPilot();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (!p.IsPS2) buf.Skip(4);
            Matrix = buf.ReadStruct<Matrix>();
            if (p.IsPC || p.IsXbox) buf.Skip(12);
            if (p.IsiOS) buf.Skip(15);
            if (p.IsAndroid) buf.Skip(16);
            if (p.IsPS2 && !p.IsPS2JP) buf.Skip(32);
            LoadEntityFlags(buf, prm);
            if (p.IsiOS) buf.Skip(1);
            if (p.IsPS2) buf.Skip(236);
            else buf.Skip(212);
            m_autoPilot = buf.ReadObject<AutoPilot>();
            m_color1 = buf.ReadByte();
            m_color2 = buf.ReadByte();
            buf.Skip(2);
            m_alarmState = buf.ReadInt16();
            buf.Skip(42);
            m_maxNumPassengers = buf.ReadByte();
            buf.Skip(3);
            m_field1D0h = buf.ReadFloat();
            m_field1D4h = buf.ReadFloat();
            m_field1D8h = buf.ReadFloat();
            m_field1DCh = buf.ReadFloat();
            buf.Skip(8);
            m_steerAngle = buf.ReadFloat();
            m_gasPedal = buf.ReadFloat();
            m_brakePedal = buf.ReadFloat();
            m_createdBy = (VehicleCreatedBy) buf.ReadByte();
            byte flags = buf.ReadByte();
            m_isLawEnforcer = (flags & 0x01) != 0;
            m_isLockedByScript = (flags & 0x08) != 0;
            m_isEngineOn = (flags & 0x10) != 0;
            m_isHandbrakeOn = (flags & 0x20) != 0;
            m_lightsOn = (flags & 0x40) != 0;
            m_hasFreebies = (flags & 0x80) != 0;
            buf.Skip(10);
            m_health = buf.ReadFloat();
            m_currentGear = buf.ReadByte();
            buf.Skip(3);
            m_changeGearTime = buf.ReadFloat();
            buf.Skip(4);
            m_timeOfDeath = buf.ReadUInt32();
            buf.Skip(2);
            m_bombTimer = buf.ReadInt16();
            buf.Skip(12);
            m_doorLock = (CarLock) buf.ReadInt32();
            if (p.IsPS2) buf.Skip(156);
            else buf.Skip(96);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (!p.IsPS2) buf.Skip(4);
            buf.Write(Matrix);
            if (p.IsPC || p.IsXbox) buf.Skip(12);
            if (p.IsiOS) buf.Skip(15);
            if (p.IsAndroid) buf.Skip(16);
            if (p.IsPS2 && !p.IsPS2JP) buf.Skip(32);
            SaveEntityFlags(buf, prm);
            if (p.IsiOS) buf.Skip(1);
            if (p.IsPS2) buf.Skip(236);
            else buf.Skip(212);
            buf.Write(m_autoPilot);
            buf.Write(m_color1);
            buf.Write(m_color2);
            buf.Skip(2);
            buf.Write(m_alarmState);
            buf.Skip(42);
            buf.Write(m_maxNumPassengers);
            buf.Skip(3);
            buf.Write(m_field1D0h);
            buf.Write(m_field1D4h);
            buf.Write(m_field1D8h);
            buf.Write(m_field1DCh);
            buf.Skip(8);
            buf.Write(m_steerAngle);
            buf.Write(m_gasPedal);
            buf.Write(m_brakePedal);
            buf.Write((byte) m_createdBy);
            byte flags = 0;
            if (IsLawEnforcer) flags |= 0x01;
            if (IsLockedByScript) flags |= 0x08;
            if (IsEngineOn) flags |= 0x10;
            if (IsHandbrakeOn) flags |= 0x20;
            if (LightsOn) flags |= 0x40;
            if (HasFreebies) flags |= 0x80;
            buf.Write(flags);
            buf.Skip(10);
            buf.Write(m_health);
            buf.Write(m_currentGear);
            buf.Skip(3);
            buf.Write(m_changeGearTime);
            buf.Skip(4);
            buf.Write(m_timeOfDeath);
            buf.Skip(2);
            buf.Write(m_bombTimer);
            buf.Skip(12);
            buf.Write((int) m_doorLock);
            if (p.IsPS2) buf.Skip(156);
            else buf.Skip(96);
        }
    }

    public enum VehicleType
    {
        Car,
        Boat
    }

    public enum VehicleCreatedBy
    {
        Unknown,
        Random,
        Mission,
        Parked,
        Permanent
    }

    public enum CarLock
    {
        None,
        Unlocked,
        Locked,
        LockoutPlayerOnly,
        LockedPlayerInside,
        LockedInitially,
        ForceShutDoors,
        SkipShutDoors
    }
}
