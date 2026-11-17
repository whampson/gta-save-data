using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class PathData : BufferedObject,
        IEnumerable<PathNode>
    {
        private ObservableArray<PathNode> m_pathNodes;

        public ObservableArray<PathNode> PathNodes
        {
            get { return m_pathNodes; }
            set { m_pathNodes = value; OnPropertyChanged(); }
        }

        public PathData()
            : this(0)
        { }

        public PathData(int size)
        {
            PathNodes = ArrayHelper.CreateArray<PathNode>((size / 2) * 8);
        }

        public static PathData Load(byte[] data)
        {
            PathData p = new PathData(data.Length);
            Serializer.Read(p, data, new GTA3SaveParams());

            return p;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            byte[] data = buf.ReadBytes(GetSize(prm));
            int n = data.Length / 2;

            Debug.Assert(n != 0);

            for (int i = 0; i < PathNodes.Count; i++)
            {
                PathNodes[i].Disabled = ((data[i / 8] & (1 << i % 8)) != 0);
            }

            for (int i = 0; i < PathNodes.Count; i++)
            {
                PathNodes[i].BetweenLevels = ((data[i / 8 + n] & (1 << i % 8)) != 0);
            }

            Debug.Assert(buf.Offset == data.Length);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            int size = SizeOf(this);
            byte[] data = new byte[size];
            int n = size / 2;

            for (int i = 0; i < PathNodes.Count; i++)
            {
                if (PathNodes[i].Disabled)
                    data[i / 8] |= (byte) (1 << i % 8);
                else
                    data[i / 8] &= (byte) ~(1 << i % 8);
            }

            for (int i = 0; i < PathNodes.Count; i++)
            {
                if (PathNodes[i].BetweenLevels)
                    data[i / 8 + n] |= (byte) (1 << i % 8);
                else
                    data[i / 8 + n] &= (byte) ~(1 << i % 8);
            }

            buf.Write(data);
            Debug.Assert(buf.Offset == size);
        }

        protected override int GetSize(SerializationParams prm)
        {
            return ((PathNodes.Count + 7) / 8) * 2;
        }

        public IEnumerator<PathNode> GetEnumerator()
        {
            return PathNodes.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
