using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class AudioScriptObject : SaveDataObject
    {
        private int m_index;
        private short m_audioId;
        private Vector3 m_position;
        private int m_audioEntity;

        public AudioScriptObject()
        {
            m_position = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_index = buf.ReadInt32();
            m_audioId = buf.ReadInt16();
            buf.ReadInt16();
            m_position = buf.ReadStruct<Vector3>();
            m_audioEntity = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<AudioScriptObject>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_index);
            buf.Write(m_audioId);
            buf.Write((short) 0);
            buf.Write(m_position);
            buf.Write(m_audioEntity);

            Debug.Assert(buf.Offset == SizeOf<AudioScriptObject>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 24;
        }
    }
}
