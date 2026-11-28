using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class AudioScriptData : SaveDataObject,
        IEnumerable<AudioScriptObject>
    {
        private ObservableArray<AudioScriptObject> m_audioScriptObjects;

        public AudioScriptData()
        {
            m_audioScriptObjects = new ObservableArray<AudioScriptObject>();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "AUD");

            int count = buf.ReadInt32();
            m_audioScriptObjects = buf.ReadArray<AudioScriptObject>(count);

            Debug.Assert(buf.Offset == size + SaveHelper.BlockHeaderSize);
            Debug.Assert(size == SizeOf(this) - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "AUD", SizeOf(this) - SaveHelper.BlockHeaderSize);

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
