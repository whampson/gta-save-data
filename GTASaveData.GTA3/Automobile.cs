using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Automobile : Vehicle
    {
        private DamageManager m_damage;

        public Automobile()
            : this(0, 0)
        { }

        public Automobile(short model)
            : this(model, 0)
        { }

        public Automobile(short model, int handle)
            : base(VehicleType.Car, model, handle)
        {
            m_damage = new DamageManager();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            base.ReadData(buf, prm);

            m_damage = buf.ReadObject<DamageManager>();
            buf.Skip(SizeOf<Automobile>(prm) - buf.Offset);    // The rest is useless

            Debug.Assert(buf.Offset == SizeOf<Automobile>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            base.WriteData(buf, prm);

            buf.Write(m_damage);
            buf.Skip(SizeOf<Automobile>(prm) - buf.Offset);

            Debug.Assert(buf.Offset == SizeOf<Automobile>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (p.IsPC || p.IsXbox) return 0x5A8;
            if (p.IsMobile) return 0x5AC;
            if (p.IsPS2JP) return 0x630;
            if (p.IsPS2) return 0x650;
            throw SizeNotDefined(p);
        }
    }
}
