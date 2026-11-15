using GTASaveData.Interfaces;
using System;
using System.Diagnostics;

namespace GTASaveData.IV
{
    public class Block : BufferedObject,
         IEquatable<Block>, IDeepClonable<Block>
    {
        public Block() { }
        public Block(Block other) : base(other) { }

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
            string tag = buf.ReadString(5);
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

        public override bool Equals(object obj)
        {
            return Equals(obj as Block);
        }

        public bool Equals(Block other)
        {
            throw new NotImplementedException();
        }

        // Non-virtual-interface (NVI) polymorphic clone. The library targets
        // netstandard2.0/2.1, which does not support covariant return types in
        // overrides (CS8830), so child classes cannot simply override DeepClone()
        // with their own return type. Instead DeepClone() stays non-virtual and
        // dispatches through the virtual DeepCloneImpl(), whose return type is
        // Block, preserving the concrete subtype at runtime.
        public Block DeepClone()
        {
            return DeepCloneImpl();
        }

        protected virtual Block DeepCloneImpl()
        {
            return new Block(this);
        }
    }
}
