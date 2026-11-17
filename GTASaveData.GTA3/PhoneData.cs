using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class PhoneData : SaveDataObject,
        IEnumerable<Phone>
    {
        public const int MaxNumPhones = 50;

        private int m_numPhones;
        private int m_numActivePhones;
        private ObservableArray<Phone> m_phones;

        public int NumPhones
        {
            get { return m_numPhones; }
            set { m_numPhones = value; OnPropertyChanged(); }
        }

        public int NumActivePhones
        {
            get { return m_numActivePhones; }
            set { m_numActivePhones = value; OnPropertyChanged(); }
        }

        public ObservableArray<Phone> Phones
        {
            get { return m_phones; }
            set { m_phones = value; OnPropertyChanged(); }
        }

        public PhoneData()
        {
            Phones = ArrayHelper.CreateArray<Phone>(MaxNumPhones);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            NumPhones = buf.ReadInt32();
            NumActivePhones = buf.ReadInt32();
            Phones = buf.ReadArray<Phone>(MaxNumPhones);

            Debug.Assert(buf.Offset == SizeOf<PhoneData>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(NumPhones);
            buf.Write(NumActivePhones);
            buf.Write(Phones, MaxNumPhones);

            Debug.Assert(buf.Offset == SizeOf<PhoneData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0xA30;
        }

        public IEnumerator<Phone> GetEnumerator()
        {
            return Phones.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
