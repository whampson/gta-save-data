using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Zone : SaveDataObject
    {
        public const int MaxNameLength = 8;

        private string m_name;
        private Vector3 m_min;
        private Vector3 m_max;
        private ZoneType m_type;
        private Level m_level;
        private short m_zoneInfoDay;
        private short m_zoneInfoNight;
        private int m_childZoneIndex;
        private int m_parentZoneIndex;
        private int m_nextZoneIndex;

        public Zone()
        {
            m_name = "";
            m_min = new Vector3();
            m_max = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_name = buf.ReadChars(MaxNameLength);
            m_min = buf.ReadStruct<Vector3>();
            m_max = buf.ReadStruct<Vector3>();
            m_type = (ZoneType) buf.ReadInt32();
            m_level = (Level) buf.ReadInt32();
            m_zoneInfoDay = buf.ReadInt16();
            m_zoneInfoNight = buf.ReadInt16();
            m_childZoneIndex = buf.ReadInt32();
            m_parentZoneIndex = buf.ReadInt32();
            m_nextZoneIndex = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<Zone>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_name.PadRight(MaxNameLength, '\0'), MaxNameLength);
            buf.Write(m_min);
            buf.Write(m_max);
            buf.Write((int) m_type);
            buf.Write((int) m_level);
            buf.Write(m_zoneInfoDay);
            buf.Write(m_zoneInfoNight);
            buf.Write(m_childZoneIndex);
            buf.Write(m_parentZoneIndex);
            buf.Write(m_nextZoneIndex);

            Debug.Assert(buf.Offset == SizeOf<Zone>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 56;
        }
    }

    public enum ZoneType
    {
        Audio,
        Info,
        Navig,
        Map
    }
}