using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// MAIN.SCM variable names, labels, and offsets.
    /// </summary>
    [SaveData]
    public partial class ScriptInfo : SaveDataObject
    {
        private byte[] m_data;
        private string m_infoText;

        public byte[] RawData
        {
            get { return m_data; }
            private set { m_data = value; OnPropertyChanged(); }
        }

        public string InfoText  // TODO: break into sections
        {
            get { return m_infoText; }
            private set { m_infoText = value; OnPropertyChanged(); }
        }

        public ScriptInfo()
        {
            m_data = new byte[0];
            m_infoText = "";
        }

        private void Decompress()
        {
            using DataBuffer compressed = new DataBuffer(m_data);
            using DataBuffer expanded = new DataBuffer();

            do
            {
                long magic = compressed.ReadInt64();     // 9E2A83C1h
                long maxBufSize = compressed.ReadInt64();
                long compBufSize = compressed.ReadInt64();
                long outBufSize = compressed.ReadInt64();
                long compBufSize2 = compressed.ReadInt64();      // why?
                long outBufSize2 = compressed.ReadInt64();       // why?

                Debug.Assert(outBufSize <= maxBufSize);
                Debug.Assert(compBufSize == compBufSize2);
                Debug.Assert(outBufSize == outBufSize2);

                byte[] compBuf = compressed.ReadBytes((int) compBufSize);
                byte[] outBuf = new byte[outBufSize];

                using (MemoryStream compressedStream = new MemoryStream(compBuf))
                using (ZLibStream inflater = new ZLibStream(compressedStream, CompressionMode.Decompress))
                {
                    int size = 0;
                    int read;
                    while ((read = inflater.Read(outBuf, size, outBuf.Length - size)) > 0)
                    {
                        size += read;
                    }

                    Debug.Assert(size == outBufSize);
                    expanded.Write(outBuf, 0, size);
                }

            } while (compressed.Position < compressed.Length);

            expanded.Seek(0);

            int dataSize = expanded.ReadInt32();
            Debug.Assert(expanded.Length == dataSize + 4);

            InfoText = Encoding.ASCII.GetString(expanded.ReadBytes(dataSize - 1));
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = buf.ReadInt32();
            m_data = buf.ReadBytes(size);

            Decompress();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_data.Length);
            buf.Write(m_data);
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 4 + m_data.Length;
        }
    }
}
