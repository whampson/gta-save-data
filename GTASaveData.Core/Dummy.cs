namespace GTASaveData
{
    /// <summary>
    /// A serializable placeholder object.
    /// </summary>
    [SaveData]
    public partial class Dummy : BufferedObject
    {
        public Dummy() : this(0) { }
        public Dummy(int size) : base(size) { }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            WorkBuffer = buf.ReadBytes(WorkBuffer.Count);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write(WorkBuffer);
        }
    }
}
