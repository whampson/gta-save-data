using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Phone : SaveDataObject
    {
        public const int MaxNumMessages = 6;

        private Vector3 m_position;
        private ObservableArray<uint> m_messages;     // wchar pointers
        private uint m_repeatedMessageStartTime;
        private int m_handle;
        private PhoneState m_state;
        private bool m_visibleToCam;

        public Phone()
        {
            m_position = new Vector3();
            m_messages = ArrayHelper.CreateArray<uint>(MaxNumMessages);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_position = buf.ReadStruct<Vector3>();
            m_messages = buf.ReadArray<uint>(MaxNumMessages);
            m_repeatedMessageStartTime = buf.ReadUInt32();
            m_handle = buf.ReadInt32();
            m_state = (PhoneState) buf.ReadUInt32();
            m_visibleToCam = buf.ReadBool();
            buf.Align4();

            Debug.Assert(buf.Offset == SizeOf<Phone>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_position);
            buf.Write(m_messages, MaxNumMessages);
            buf.Write(m_repeatedMessageStartTime);
            buf.Write(m_handle);
            buf.Write((int) m_state);
            buf.Write(m_visibleToCam);
            buf.Align4();

            Debug.Assert(buf.Offset == SizeOf<Phone>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x34;
        }
    }

    public enum PhoneState
    {
        Free,
        ReportingCrime,
        MessageRemoved = 3,
        OneTimeMessageSet,
        RepeatedMessageSet,
        RepeatedMessageShownOnce,
        OneTimeMessageStarted,
        RepeatedMessageStarted,
        Ringing
    }
}
