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

        public int Index
        {
            get { return m_index; }
            set { m_index = value; OnPropertyChanged(); }
        }

        public short AudioId
        {
            get { return m_audioId; }
            set { m_audioId = value; OnPropertyChanged(); }
        }

        public Vector3 Position
        {
            get { return m_position; }
            set { m_position = value; OnPropertyChanged(); }
        }

        public int AudioEntity
        {
            get { return m_audioEntity; }
            set { m_audioEntity = value; OnPropertyChanged(); }
        }

        public AudioScriptObject()
        {
            Position = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            Index = buf.ReadInt32();
            AudioId = buf.ReadInt16();
            buf.ReadInt16();
            Position = buf.ReadStruct<Vector3>();
            AudioEntity = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<AudioScriptObject>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(Index);
            buf.Write(AudioId);
            buf.Write((short) 0);
            buf.Write(Position);
            buf.Write(AudioEntity);

            Debug.Assert(buf.Offset == SizeOf<AudioScriptObject>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 24;
        }
    }
}
