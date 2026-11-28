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

        public PhoneData()
        {
            m_phones = ArrayHelper.CreateArray<Phone>(MaxNumPhones);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_numPhones = buf.ReadInt32();
            m_numActivePhones = buf.ReadInt32();
            m_phones = buf.ReadArray<Phone>(MaxNumPhones);

            Debug.Assert(buf.Offset == SizeOf<PhoneData>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_numPhones);
            buf.Write(m_numActivePhones);
            buf.Write(m_phones, MaxNumPhones);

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
