using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class ObjectPool : SaveDataObject
    {
        private ObservableArray<PhysicalObject> m_objects;

        public ObjectPool()
        {
            m_objects = new ObservableArray<PhysicalObject>();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int numObjects = buf.ReadInt32();
            m_objects = buf.ReadArray<PhysicalObject>(numObjects);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_objects.Count);
            buf.Write(m_objects);
        }

        protected override int GetSize(SerializationParams prm)
        {
            return (SizeOf<PhysicalObject>(prm) * m_objects.Count) + sizeof(int);
        }
    }
}
