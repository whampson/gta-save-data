using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class AudioScriptData : TaggedBlock<AudioScriptData>,
        IEnumerable<AudioScriptObject>
    {
        protected override string BlockTag => "AUD";

        private ObservableArray<AudioScriptObject> m_audioScriptObjects;

        public AudioScriptData()
        {
            m_audioScriptObjects = new ObservableArray<AudioScriptObject>();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = ReadBlockHeader(buf);

            int count = buf.ReadInt32();
            m_audioScriptObjects = buf.ReadArray<AudioScriptObject>(count);

            VerifyBlockSize(buf, size, SizeOf(this));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            WriteBlockHeader(buf, SizeOf(this) - SaveHelper.BlockHeaderSize);

            buf.Write(m_audioScriptObjects.Count);
            buf.Write(m_audioScriptObjects);

            Debug.Assert(buf.Offset == SizeOf(this));
        }

        protected override int GetSize(SerializationParams prm)
        {
            return SizeOf<AudioScriptObject>() * m_audioScriptObjects.Count
                + SaveHelper.BlockHeaderSize
                + sizeof(int);
        }

        public IEnumerator<AudioScriptObject> GetEnumerator()
        {
            return AudioScriptObjects.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
