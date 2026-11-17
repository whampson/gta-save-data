using GTASaveData.Interfaces;
using System;
using System.Diagnostics;

namespace GTASaveData.GTA4
{
    [SaveData]
    public partial class Block : BufferedObject
    {
        public Block() { }

        protected struct BlockHeader
        {
            public int BlockSize;
        }

        public ObservableArray<byte> Data
        {
            get { return WorkBuffer; }
            set { WorkBuffer = value; OnPropertyChanged(); }
        }

        protected BlockHeader ReadBlockHeader(DataBuffer buf)
        {
            string tag = buf.ReadChars(5);
            Debug.Assert(tag == "BLOCK");

            BlockHeader head = new BlockHeader
            {
                BlockSize = buf.ReadInt32()
            };
            return head;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            BlockHeader head = ReadBlockHeader(buf);
            WorkBuffer = buf.ReadBytes(head.BlockSize - 9);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write("BLOCK", zeroTerminate: false);
            buf.Write(WorkBuffer.Count + 9);
            buf.Write(WorkBuffer);
        }
    }
}
