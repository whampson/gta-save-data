using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class VehiclePool : SaveDataObject
    {
        private ObservableArray<Automobile> m_cars;
        private ObservableArray<Boat> m_boats;

        public ObservableArray<Automobile> Cars
        {
            get { return m_cars; }
            set { m_cars = value; OnPropertyChanged(); }
        }

        public ObservableArray<Boat> Boats
        {
            get { return m_boats; }
            set { m_boats = value; OnPropertyChanged(); }
        }

        public VehiclePool()
        {
            Cars = new ObservableArray<Automobile>();
            Boats = new ObservableArray<Boat>();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int numCars = buf.ReadInt32();
            int numBoats = buf.ReadInt32();

            Cars.Clear();
            Boats.Clear();

            for (int i = 0; i < numCars + numBoats; i++)
            {
                VehicleType type = (VehicleType) buf.ReadInt32();
                short model = buf.ReadInt16();
                int handle = buf.ReadInt32();
                if (type == VehicleType.Car)
                {
                    Automobile a = new Automobile(model, handle);
                    Serializer.Read(a, buf, prm);
                    Cars.Add(a);
                }
                else if (type == VehicleType.Boat)
                {
                    Boat b = new Boat(model, handle);
                    Serializer.Read(b, buf, prm);
                    Boats.Add(b);
                }
            }

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            List<Vehicle> vehicles = Cars.Select(x => x as Vehicle).Concat(Boats.Select(x => x as Vehicle)).ToList();

            buf.Write(Cars.Count);
            buf.Write(Boats.Count);

            foreach (Vehicle v in vehicles)
            {
                buf.Write((int) v.Type);
                buf.Write(v.ModelIndex);
                buf.Write(v.Handle);
                buf.Write(v);
            }

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            int headerSize = 2 * sizeof(int) + sizeof(short);
            int sizeOfCars = (SizeOf<Automobile>(prm) + headerSize) * Cars.Count;
            int sizeOfBoats = (SizeOf<Boat>(prm) + headerSize) * Boats.Count;

            return 2 * sizeof(int) + sizeOfCars + sizeOfBoats;
        }
    }
}