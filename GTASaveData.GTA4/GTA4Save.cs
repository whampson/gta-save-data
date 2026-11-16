using GTASaveData.Extensions;
using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace GTASaveData.GTA4
{
    public class GTA4SaveParams : SerializationParams, ISaveFileParams<GTA4SaveParams>
    {
        // TODO: add custom params here!

        public static GTA4SaveParams GetDefaults(FileLayout t)
        {
            return GetDefaults<GTA4SaveParams>(t, GTA4Save.FileLayouts.GetAll(), p =>
            {
                if (t == GTA4Save.FileLayouts.Xbox360 || t == GTA4Save.FileLayouts.PS3)
                {
                    p.BigEndian = true;
                }
            });
        }
    }

    public enum BlockId : int
    {
        SimpleVars = 0,
        Pickups = 7,
    }

    /// <summary>
    /// Represents a <i>Grand Theft Auto IV</i> save file.
    /// </summary>
    public class GTA4Save : SaveFile<GTA4SaveParams>, ISaveFile,
        IEquatable<GTA4Save>, IDeepClonable<GTA4Save>
    {
        public const int MaxNameLength = 128;

        public struct SaveHeader
        {
            public int Version;
            public int SaveSizeInBytes;    // TODO: is this accurate or have any use at all?
            public int ScriptSpaceSize;    // TODO: is this accurate or have any use at all?
            public string LastMissionPassedName;
        }

        SaveHeader m_header;
        private DateTime m_timestamp; // not saved in file
        private ObservableArray<Block> m_blockData;

        public SaveHeader Header
        {
            get { return m_header; }
        }

        public string Title
        {
            get { return m_header.LastMissionPassedName; }
            set { m_header.LastMissionPassedName = value; OnPropertyChanged(); }
        }

        public DateTime Timestamp
        {
            get { return m_timestamp; }
            set { m_timestamp = value; OnPropertyChanged(); }
        }

        public SimpleVariables SimpleVars
        {
            get { return m_blockData[0] as SimpleVariables; }
            set { m_blockData[0] = value; OnPropertyChanged(); }
        }

        public PickupData Pickups
        {
            get { return m_blockData[(int) BlockId.Pickups] as PickupData; }
            set { m_blockData[(int) BlockId.Pickups] = value; OnPropertyChanged(); }
        }

        public static bool TryDetectFileLayout(string path, out FileLayout t)
        {
            return TryDetectFileLayout<GTA4Save>(path, out t);
        }

        public static bool TryDetectFileLayout(byte[] buf, out FileLayout t)
        {
            return TryDetectFileLayout<GTA4Save>(buf, out t);
        }

        public static bool TryLoad(string path, out GTA4Save saveData)
        {
            return TryLoad(path, FileLayout.Default, out saveData);
        }

        public static bool TryLoad(string path, FileLayout t, out GTA4Save saveData)
        {
            return TryLoad<GTA4Save>(path, t, out saveData);
        }

        public static bool TryDeserialize(byte[] buf, GTA4SaveParams param, out GTA4Save saveData)
        {
            return TryDeserialize<GTA4Save>(buf, param, out saveData);
        }

        public static GTA4Save Load(string path)
        {
            return Load(path, FileLayout.Default);
        }

        public static GTA4Save Load(string path, FileLayout t)
        {
            return Load<GTA4Save>(path, t);
        }

        public static GTA4Save Deserialize(byte[] buf, GTA4SaveParams param)
        {
            return Deserialize<GTA4Save>(buf, param);
        }

        public GTA4Save()
            : base(Game.GTA4)
        {
            Title = "";
            m_blockData = new ObservableArray<Block>();
        }

        public GTA4Save(GTA4Save other)
            : base(Game.GTA4)
        {
            m_header = other.m_header;
            m_timestamp = other.Timestamp;
            m_blockData = ArrayHelper.DeepClone(other.m_blockData);
        }

        private SaveHeader ReadSaveHeader(DataBuffer file)
        {
            SaveHeader head = new SaveHeader
            {
                Version = file.ReadInt32(),
                SaveSizeInBytes = file.ReadInt32(),
                ScriptSpaceSize = file.ReadInt32()
            };

            string tag = file.ReadChars(4);
            Debug.Assert(tag == "SAVE");

            if (FileLayout == GTA4Save.FileLayouts.PC)
            {
                head.LastMissionPassedName = file.ReadChars(128, unicode: true);
            }

            return head;
        }

        protected override void Load(DataBuffer file)
        {
            byte[] data = file.GetBuffer();
            int pSaveHeader = data.FindFirst("SAVE".GetAsciiBytes()) - 12;
            int pConsoleHeader = data.FindFirst("CON ".GetAsciiBytes());
            int[] pBlocks = data.FindAll("BLOCK".GetAsciiBytes());

            file.Seek(pSaveHeader);
            m_header = ReadSaveHeader(file);

            for (int i = 0; i <  pBlocks.Length; i++)
            {
                Block b;
                file.Seek(pBlocks[i]);
                switch ((BlockId) i)
                {
                    case BlockId.SimpleVars:
                        b = file.ReadObject<SimpleVariables>();
                        break;
                    case BlockId.Pickups:
                        b = file.ReadObject<PickupData>();
                        break;
                    default:
                        b = file.ReadObject<Block>();
                        break;
                }
                Debug.Assert(b != null);
                m_blockData.Add(b);
            }
        }

        protected override void Save(DataBuffer file)
        {
            throw new NotImplementedException();        // TODO
        }

        protected override bool DetectFileLayout(byte[] data, out FileLayout t)
        {
            int pSaveHeader = data.FindFirst("SAVE".GetAsciiBytes()) - 12;
            int pConsoleHeader = data.FindFirst("CON ".GetAsciiBytes());

            if (pSaveHeader < 0)
            {
                goto Invalid;
            }

            using (DataBuffer buf = new DataBuffer(data))
            {
                t = FileLayout.Default;
                Console.WriteLine($"pSaveHeader={pSaveHeader}");

                buf.Seek(pSaveHeader);
                int version = buf.ReadInt32();
                if (version == 0x38000000)  // PS3/X360 (console) save
                {
                    buf.BigEndian = true;
                    t = pConsoleHeader >= 0
                        ? FileLayouts.Xbox360
                        : FileLayouts.PS3;

                    // TODO: further distinguish X360 and PS3
                }
                else if (version == 0x39)   // PC save
                {
                    t = FileLayouts.PC;
                }

                int[] pBlocks = data.FindAll("BLOCK".GetAsciiBytes()).ToArray();
                if (pBlocks.Length < 30)
                {
                    goto Invalid;
                }

                return true;
            }

        Invalid:
            t = FileLayout.Default;
            return false;
        }

        protected override int GetSize(SerializationParams p)
        {
            throw new NotImplementedException();        // TODO
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as GTA4Save);
        }

        public bool Equals(GTA4Save other)
        {
            if (other == null)
            {
                return false;
            }

            return Title.Equals(other.Title)
                && Timestamp.Equals(other.Timestamp)
                && Header.Equals(other.Header)
                && SimpleVars.Equals(other.SimpleVars)
                && Pickups.Equals(other.Pickups)
                && m_blockData.Equals(other.m_blockData);
        }

        public GTA4Save DeepClone()
        {
            return new GTA4Save(this);
        }

        public static class FileLayouts
        {
            public static readonly FileLayout PC = new FileLayout(
                nameof(PC)
            );

            public static readonly FileLayout PS3 = new FileLayout(
                nameof(PS3)
            );

            public static readonly FileLayout Xbox360 = new FileLayout(
                nameof(Xbox360)
            );

            public static FileLayout[] GetAll()
            {
                return new FileLayout[] { PC, PS3, Xbox360 };
            }
        }
    }
}
