using System;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class DamageManager : SaveDataObject
    {
        public const int NumWheels = 4;
        public const int NumDoors = 6;
        public const int NumLights = 4;
        public const int NumPanels = 7;

        private float m_wheelDamageEffect;
        private byte m_engine;
        private ObservableArray<WheelStatus> m_wheels;
        private ObservableArray<DoorStatus> m_doors;
        private ObservableArray<LightStatus> m_lights;
        private ObservableArray<PanelStatus> m_panels;
        private int m_field24h;

        public DamageManager()
        {
            m_wheelDamageEffect = 0.75f;
            m_wheels = ArrayHelper.CreateArray<WheelStatus>(NumWheels);
            m_doors = ArrayHelper.CreateArray<DoorStatus>(NumDoors);
            m_lights = ArrayHelper.CreateArray<LightStatus>(NumLights);
            m_panels = ArrayHelper.CreateArray<PanelStatus>(NumPanels);
            m_field24h = 1;
        }

        public WheelStatus GetWheelStatus(Wheel wheel)
        {
            return Wheels[(int) wheel];
        }

        public void SetWheelStatus(Wheel wheel, WheelStatus status)
        {
            Wheels[(int) wheel] = status;
        }

        public DoorStatus GetDoorStatus(Door door)
        {
            return Doors[(int) door];
        }

        public void SetDoorStatus(Door door, DoorStatus status)
        {
            Doors[(int) door] = status;
        }

        public LightStatus GetLightStatus(Light light)
        {
            return Lights[(int) light];
        }

        public void SetLightStatus(Light light, LightStatus status)
        {
            Lights[(int) light] = status;
        }

        public PanelStatus GetPanelStatus(Panel panel)
        {
            return Panels[(int) panel];
        }

        public void SetPanelStatus(Panel panel, PanelStatus status)
        {
            Panels[(int) panel] = status;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_wheelDamageEffect = buf.ReadFloat();
            m_engine = buf.ReadByte();
            m_wheels = buf.ReadArray<WheelStatus>(NumWheels);
            m_doors = buf.ReadArray<DoorStatus>(NumDoors);
            buf.Skip(1);
            int lightStatus = buf.ReadInt32();
            int panelStatus = buf.ReadInt32();
            m_field24h = buf.ReadInt32();

            m_lights.Clear();
            for (int i = 0; i < NumLights; i++)
            {
                m_lights.Add((LightStatus) (lightStatus & 0x3));
                lightStatus >>= 2;
            }

            m_panels.Clear();
            for (int i = 0; i < NumPanels; i++)
            {
                m_panels.Add((PanelStatus) (panelStatus & 0xF));
                panelStatus >>= 4;
            }

            Debug.Assert(buf.Offset == SizeOf<DamageManager>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            int lightStatus = 0;
            int panelStatus = 0;

            for (int i = 0; i < NumLights; i++)
            {
                lightStatus |= (((int) m_lights[i]) & 0x3) << (i * 2);
            }

            for (int i = 0; i < NumPanels; i++)
            {
                panelStatus |= (((int) m_panels[i]) & 0xF) << (i * 4);
            }

            buf.Write(m_wheelDamageEffect);
            buf.Write(m_engine);
            buf.Write(m_wheels, NumWheels);
            buf.Write(m_doors, NumDoors);
            buf.Skip(1);
            buf.Write(lightStatus);
            buf.Write(panelStatus);
            buf.Write(m_field24h);

            Debug.Assert(buf.Offset == SizeOf<DamageManager>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x1C;
        }
    }

    public enum EngineStatus : byte
    {
        Steam1 = 100,
        Steam2 = 150,
        Smoke = 200,
        OnFire = 225,
    }

    public enum Door
    {
        Hood,
        Trunk,
        FrontLeft,
        FrontRight,
        RearLeft,
        RearRight
    }

    public enum DoorStatus : byte
    {
        Ok,
        Smashed,
        Swinging,
        Missing
    }

    public enum Wheel
    {
        FrontLeft,
        FrontRight,
        RearLeft,
        RearRight
    }

    public enum WheelStatus : byte
    {
        Ok,
        Burst,
        Missing
    }

    public enum Light
    {
        FrontLeft,
        FrontRight,
        RearLeft,
        RearRight
    }

    public enum LightStatus
    {
        Ok,
        Broken
    }

    public enum Panel
    {
        FrontLeft,
        FrontRight,
        RearLeft,
        RearRight,
        Windscreen,
        BumperFront,
        BumperRear
    }

    public enum PanelStatus
    {
        Ok,
        Smashed1,
        Smashed2,
        Missing
    }
}
