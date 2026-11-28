using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class RestartPoint : SaveDataObject
    {
        private Vector3 m_position;
        private float m_angle;

        public RestartPoint()
        {
            m_position = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_position = buf.ReadStruct<Vector3>();
            m_angle = buf.ReadFloat();

            Debug.Assert(buf.Offset == SizeOf<RestartPoint>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_position);
            buf.Write(m_angle);

            Debug.Assert(buf.Offset == SizeOf<RestartPoint>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 16;
        }
    }
}
