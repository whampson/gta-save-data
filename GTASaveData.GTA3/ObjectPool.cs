using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class ObjectPool : SaveDataObject,
        IEnumerable<PhysicalObject>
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

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_objects.Count);
            buf.Write(m_objects);

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            return (SizeOf<PhysicalObject>(prm) * m_objects.Count) + sizeof(int);
        }

        public IEnumerator<PhysicalObject> GetEnumerator()
        {
            return Objects.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
