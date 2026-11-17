using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Streaming : SaveDataObject
    {
        public const int NumModels = 200;

        private ObservableArray<StreamingFlags> m_modelFlags;
        public ObservableArray<StreamingFlags> ModelFlags
        {
            get { return m_modelFlags; }
            set { m_modelFlags = value; OnPropertyChanged(); }
        }

        public Streaming()
        {
            ModelFlags = ArrayHelper.CreateArray<StreamingFlags>(NumModels);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            ModelFlags = buf.ReadArray<StreamingFlags>(NumModels);

            Debug.Assert(buf.Offset == SizeOf<Streaming>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(ModelFlags, NumModels);

            Debug.Assert(buf.Offset == SizeOf<Streaming>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 200;
        }
    }

    [Flags]
    public enum StreamingFlags : byte
    {
        None,
        DontRemove = 1,
        ScriptOwned = 2,
        Dependency = 4,
        Priority = 8,
        NoFade = 16,
        CantRemove = DontRemove | ScriptOwned,
        KeepInMemory = DontRemove | ScriptOwned | Dependency
    }
}
