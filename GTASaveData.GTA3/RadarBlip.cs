using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class RadarBlip : SaveDataObject
    {
        [SaveDataPropertyName("Color")]
        private int m_colorId;

        private RadarBlipType m_type;

        [SaveDataPropertyName("EntityHandle")]
        private int m_handle;

        private Vector2 m_radarPosition;

        [SaveDataPropertyName("MarkerPosition")]
        private Vector3 m_worldPosition;

        [SaveDataPropertyName("Index")]
        private short m_blipIndex;

        private bool m_isBright;
        private bool m_inUse;

        [SaveDataPropertyName("DebugSphereRadius")]
        private float m_radius;

        private short m_scale;
        private RadarBlipDisplay m_display;
        private RadarBlipSprite m_sprite;

        public bool IsValid => Type != RadarBlipType.None;

        public bool HasSprite => Sprite != RadarBlipSprite.None;

        public bool IsVisible => IsValid && InUse &&
            Display != RadarBlipDisplay.None &&
            ((!HasSprite && Scale > 0) || HasSprite);

        public RadarBlip()
        {
            m_blipIndex = 1;
            m_radarPosition = new Vector2();
            m_worldPosition = new Vector3();
        }

        public void Invalidate()
        {
            Index = 1;
            Display = RadarBlipDisplay.None;
            Type = RadarBlipType.None;
            InUse = false;
            Scale = 0;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_colorId = buf.ReadInt32();
            m_type = (RadarBlipType) buf.ReadInt32();
            m_handle = buf.ReadInt32();
            m_radarPosition = buf.ReadStruct<Vector2>();
            m_worldPosition = buf.ReadStruct<Vector3>();
            m_blipIndex = buf.ReadInt16();
            m_isBright = buf.ReadBool();
            m_inUse = buf.ReadBool();
            m_radius = buf.ReadFloat();
            m_scale = buf.ReadInt16();
            m_display = (RadarBlipDisplay) buf.ReadInt16();
            m_sprite = (RadarBlipSprite) buf.ReadInt16();
            buf.ReadInt16();

            Debug.Assert(buf.Offset == SizeOf<RadarBlip>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_colorId);
            buf.Write((int) m_type);
            buf.Write(m_handle);
            buf.Write(m_radarPosition);
            buf.Write(m_worldPosition);
            buf.Write(m_blipIndex);
            buf.Write(m_isBright);
            buf.Write(m_inUse);
            buf.Write(m_radius);
            buf.Write(m_scale);
            buf.Write((short) m_display);
            buf.Write((short) m_sprite);
            buf.Write((short) 0);

            Debug.Assert(buf.Offset == SizeOf<RadarBlip>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x30;
        }
    }

    [Flags]
    public enum RadarBlipDisplay
    {
        [Description("None")]
        None,

        [Description("Marker")]
        Marker,

        [Description("Blip")]
        Blip,

        [Description("Marker & Blip")]
        MarkerAndBlip
    }

    public enum RadarBlipType
    {
        [Description("None")]
        None,

        [Description("Car")]
        Car,

        [Description("Character")]
        Char,

        [Description("Object")]
        Object,

        [Description("Coordinate")]
        Coord,

        [Description("Contact Point")]
        ContactPoint
    }

    public enum RadarBlipSprite
    {
        None,
        Asuka,
        Bomb,
        Cat,
        Centre,
        Copcar,
        Don,
        Eight,
        El,
        Ice,
        Joey,
        Kenji,
        Liz,
        Luigi,
        North,
        Ray,
        Sal,
        Save,
        Spray,
        Tony,
        Weapon
    }
}
