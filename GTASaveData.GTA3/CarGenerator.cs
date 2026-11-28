using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class CarGenerator : SaveDataObject
    {
        [SaveDataPropertyName("Model")]
        private int m_modelIndex;

        private Vector3 m_position;
        private float m_heading;
        private short m_color1;
        private short m_color2;
        private bool m_forceSpawn;
        private byte m_alarmChance;
        private byte m_lockedChance;
        private ushort m_minDelay;
        private ushort m_maxDelay;
        private uint m_timer;
        private int m_handle;
        private bool m_enabled;
        private bool m_isBlocking;

        [SaveDataPropertyName("CollisionBoundingMin")]
        private Vector3 m_vecInf;

        [SaveDataPropertyName("CollisionBoundingMax")]
        private Vector3 m_vecSup;

        [SaveDataPropertyName("CollisionSize")]
        private float m_colSize;

        public CarGenerator()
        {
            m_position = new Vector3();
            m_vecInf = new Vector3();
            m_vecSup = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_modelIndex = buf.ReadInt32();
            m_position = buf.ReadStruct<Vector3>();
            m_heading = buf.ReadFloat();
            m_color1 = buf.ReadInt16();
            m_color2 = buf.ReadInt16();
            m_forceSpawn = buf.ReadBool();
            m_alarmChance = buf.ReadByte();
            m_lockedChance = buf.ReadByte();
            buf.ReadByte();
            m_minDelay = buf.ReadUInt16();
            m_maxDelay = buf.ReadUInt16();
            m_timer = buf.ReadUInt32();
            m_handle = buf.ReadInt32();
            m_enabled = buf.ReadBool(2);
            m_isBlocking = buf.ReadBool();
            buf.ReadByte();
            m_vecInf = buf.ReadStruct<Vector3>();
            m_vecSup = buf.ReadStruct<Vector3>();
            m_colSize = buf.ReadFloat();

            Debug.Assert(buf.Offset == GetSize(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_modelIndex);
            buf.Write(m_position);
            buf.Write(m_heading);
            buf.Write(m_color1);
            buf.Write(m_color2);
            buf.Write(m_forceSpawn);
            buf.Write(m_alarmChance);
            buf.Write(m_lockedChance);
            buf.Write((byte) 0);
            buf.Write(m_minDelay);
            buf.Write(m_maxDelay);
            buf.Write(m_timer);
            buf.Write(m_handle);
            buf.Write((short) (Enabled ? -1 : 0));
            buf.Write(m_isBlocking);
            buf.Write((byte) 0);
            buf.Write(m_vecInf);
            buf.Write(m_vecSup);
            buf.Write(m_colSize);

            Debug.Assert(buf.Offset == GetSize(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x48;
        }
    }
}
