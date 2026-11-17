using GTASaveData.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class ObjectPool : SaveDataObject,
        IEnumerable<PhysicalObject>
    {
        private ObservableArray<PhysicalObject> m_objects;

        public ObservableArray<PhysicalObject> Objects
        {
            get { return m_objects; }
            set { m_objects = value; OnPropertyChanged(); }
        }

        public PhysicalObject this[int i]
        {
            get { return Objects[i]; }
            set { Objects[i] = value; OnPropertyChanged(); }
        }

        public ObjectPool()
        {
            Objects = new ObservableArray<PhysicalObject>();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int numObjects = buf.ReadInt32();
            Objects = buf.ReadArray<PhysicalObject>(numObjects);

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(Objects.Count);
            buf.Write(Objects);

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            return (SizeOf<PhysicalObject>(prm) * Objects.Count) + sizeof(int);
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
