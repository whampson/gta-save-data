using GTASaveData.Interfaces;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace GTASaveData.LCS
{
    public class LCSSaveParams : SerializationParams
    {
        [JsonIgnore] public bool IsMobile => IsMobile32 || IsMobile64;
        [JsonIgnore] public bool IsMobile32 => FileLayout == LCSSave.FileLayouts.Mobile32;
        [JsonIgnore] public bool IsMobile64 => FileLayout == LCSSave.FileLayouts.Mobile64;
        [JsonIgnore] public bool IsPS2 => FileLayout == LCSSave.FileLayouts.PS2;
        [JsonIgnore] public bool IsPSP => FileLayout == LCSSave.FileLayouts.PSP;

        public static LCSSaveParams GetDefaults(FileLayout t)
        {
            bool isValid = t.IsOneOf(LCSSave.FileLayouts.GetAll());
            if (!isValid)
                return null;

            LCSSaveParams p = new LCSSaveParams() {
                FileLayout = t,
                PaddingType = PaddingScheme.Skip,
                BigEndian = false,
            };
            return p;
        }
    }

    public enum DataBlock
    {
        SimpleVars,
        Scripts,
        Garages,
        PlayerInfo,
        Stats
    }

    public class LCSSave : SaveFileStories<LCSSaveParams>,
        IEquatable<LCSSave>, IDeepClonable<LCSSave>
    {
        private const int SizeOfGameInBytes = 0x19000;

        private SimpleVariables m_simpleVars;
        private ScriptData m_scripts;
        private GarageData m_garages;
        private PlayerInfo m_playerInfo;
        private Stats m_stats;

        [JsonIgnore] public bool IsPS2 => Params.IsPS2;
        [JsonIgnore] public bool IsPSP => Params.IsPSP;
        [JsonIgnore] public bool IsMobile => Params.IsMobile;
        [JsonIgnore] public bool IsMobile32 => Params.IsMobile32;
        [JsonIgnore] public bool IsMobile64 => Params.IsMobile64;

        public SimpleVariables SimpleVars
        {
            get { return m_simpleVars; }
            set { m_simpleVars = value; OnPropertyChanged(); }
        }

        public ScriptData Scripts
        {
            get { return m_scripts; }
            set { m_scripts = value; OnPropertyChanged(); }
        }

        public GarageData Garages
        {
            get { return m_garages; }
            set { m_garages = value; OnPropertyChanged(); }
        }

        public PlayerInfo PlayerInfo
        {
            get { return m_playerInfo; }
            set { m_playerInfo = value; OnPropertyChanged(); }
        }

        public Stats Stats
        {
            get { return m_stats; }
            set { m_stats = value; OnPropertyChanged(); }
        }

        public static LCSSave LoadFromFile(string path, FileLayout t)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            if (t == FileLayout.Default)
            {
                if (!TryGetFileLayout<LCSSave>(path, out t))
                {
                    throw new InvalidDataException("Unable to detect file type!");
                }
            }

            LCSSaveParams p = LCSSaveParams.GetDefaults(t)
                ?? throw new InvalidDataException($"Invalid file type! ({t})");

            return LoadFromFile<LCSSave>(path, p, out _);
        }

        public static bool TryLoadFromFile(string path, FileLayout t, out LCSSave saveData)
        {
            if (t == FileLayout.Default)
            {
                if (!TryGetFileLayout<LCSSave>(path, out t))
                {
                    throw new InvalidDataException("Unable to detect file type!");
                }
            }

            LCSSaveParams p = LCSSaveParams.GetDefaults(t)
                ?? throw new InvalidDataException($"Invalid file type! ({t})");

            return TryLoadFromFile(path, p, out saveData);
        }

        public static bool TryGetFileLayout(string path, out FileLayout t)
        {
            return TryGetFileLayout<LCSSave>(path, out t);
        }

        public LCSSave()
            : base(Game.LCS)
        {
            SimpleVars = new SimpleVariables();
            Scripts = new ScriptData();
            Garages = new GarageData();
            PlayerInfo = new PlayerInfo();
            Stats = new Stats();
        }

        public LCSSave(LCSSave other)
            : base(Game.LCS)
        {
            SimpleVars = new SimpleVariables(other.SimpleVars);
            Scripts = new ScriptData(other.Scripts);
            Garages = new GarageData(other.Garages);
            PlayerInfo = new PlayerInfo(other.PlayerInfo);
            Stats = new Stats(other.Stats);
        }

        protected override void Load(DataBuffer file)
        {
            int totalSize = 0;

            totalSize += Align4(ReadDataBlock(file, "SIMP", out SimpleVariables simp));
            SimpleVars = simp;
            totalSize += Align4(ReadDataBlock(file, "SRPT", out ScriptData srpt));
            Scripts = srpt;
            totalSize += Align4(ReadDataBlock(file, "GRGE", out GarageData grge));
            Garages = grge;
            totalSize += Align4(ReadDataBlock(file, "PLYR", out PlayerInfo plyr));
            PlayerInfo = plyr;
            totalSize += Align4(ReadDataBlock(file, "STAT", out Stats stat));
            Stats = stat;

            if (IsPS2)
            {
                file.Skip(SizeOfGameInBytes - totalSize);
            }
        }

        protected override void Save(DataBuffer file)
        {
            int totalSize = 0;
            CheckSum = 0;

            totalSize += Align4(WriteDataBlock(file, "SIMP", SimpleVars));
            totalSize += Align4(WriteDataBlock(file, "SRPT", Scripts));
            totalSize += Align4(WriteDataBlock(file, "GRGE", Garages));
            totalSize += Align4(WriteDataBlock(file, "PLYR", PlayerInfo));
            totalSize += Align4(WriteDataBlock(file, "STAT", Stats));

            if (IsPS2)
            {
                int oldMark = file.Mark();

                totalSize += file.Pad(SizeOfGameInBytes - totalSize - 4);

                CheckSum += file.GetBytesFromMark().Sum(x => x);
                file.MarkNotSaved(sizeof(uint));
                totalSize += file.Write(CheckSum);
                Debug.Assert(totalSize == SizeOfGameInBytes);

                file.MarkedPosition = oldMark;
            }
        }

        protected override bool DetectFileLayout(byte[] data, out FileLayout fmt)
        {
            const int SimpSizePS2 = 0xF8;
            const int SimpSizePSP = 0xBC;

            using (DataBuffer buf = new DataBuffer(data))
            {
                if (buf.Length < 0x1000) goto DetectionFailed;
                buf.Skip(4);

                int simpSize = buf.ReadInt32();
                int skip = simpSize + 4;
                if (skip < 0 || buf.Position + skip + 4 > buf.Length) goto DetectionFailed;
                buf.Skip(skip);

                int srptSize = buf.ReadInt32();
                int srptOffset = buf.Position;
                if (buf.Position + 12 > buf.Length) goto DetectionFailed;
                buf.Skip(8);

                int globalsSize = buf.ReadInt32();

                skip = globalsSize + 0x7C0;
                if (skip < 0 || buf.Position + skip + 4 > buf.Length) goto DetectionFailed;
                buf.Skip(skip);

                int numRunningScripts = buf.ReadInt32();
                if (numRunningScripts <= 0) goto DetectionFailed;
                int runningScriptSize = (srptOffset + srptSize - buf.Position) / numRunningScripts;

                if (simpSize == SimpSizePS2)
                {
                    fmt = FileLayouts.PS2;
                    return true;
                }
                if (simpSize == SimpSizePSP)
                {
                    fmt = FileLayouts.PSP;
                    return true;
                }
                if (runningScriptSize == RunningScript.Size32)
                {
                    fmt = FileLayouts.Mobile32;
                    return true;
                }
                if (runningScriptSize == RunningScript.Size64)
                {
                    fmt = FileLayouts.Mobile64;
                    return true;
                }
            }

        DetectionFailed:
            fmt = FileLayout.Default;
            return false;
        }

        protected override int GetSize(SerializationParams p)
        {
            if (p is LCSSaveParams param)
            {
                int size = 0;
                size += Align4(SizeOf(SimpleVars, param)) + 8;
                size += Align4(SizeOf(Scripts, param)) + 8;
                size += Align4(SizeOf(Garages, param)) + 8;
                size += Align4(SizeOf(PlayerInfo, param)) + 8;
                size += Align4(SizeOf(Stats, param)) + 8;

                if (param.IsPS2) size += (SizeOfGameInBytes - size);

                return size;
            }
            throw new InvalidDataException($"The type of SerializationParameters ({p.GetType().Name}) is invalid for this type ({GetType().Name}).");
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as LCSSave);
        }

        public bool Equals(LCSSave other)
        {
            if (other == null)
            {
                return false;
            }

            return SimpleVars.Equals(other.SimpleVars)
                && Scripts.Equals(other.Scripts)
                && Garages.Equals(other.Garages)
                && PlayerInfo.Equals(other.PlayerInfo)
                && Stats.Equals(other.Stats);
        }

        public LCSSave DeepClone()
        {
            return new LCSSave(this);
        }

        public static class FileLayouts
        {
            public static readonly FileLayout Mobile32 = new FileLayout(nameof(Mobile32));

            public static readonly FileLayout Mobile64 = new FileLayout(nameof(Mobile64));

            public static readonly FileLayout PS2 = new FileLayout(nameof(PS2));

            public static readonly FileLayout PSP = new FileLayout(nameof(PSP));

            public static FileLayout[] GetAll()
            {
                return new FileLayout[] { Mobile32, Mobile64, PS2, PSP };
            }

            /// <summary>
            /// Gets the set of <see cref="Platform"/>s that can produce the given file layout.
            /// </summary>
            /// <remarks>
            /// The mobile save layouts (<see cref="Mobile32"/> and <see cref="Mobile64"/>) are
            /// shared by Android and iOS, so both report as compatible with both platforms.
            /// </remarks>
            public static Platform[] GetCompatiblePlatforms(FileLayout fileLayout)
            {
                if (fileLayout == Mobile32 || fileLayout == Mobile64) return new[] { Platform.Android, Platform.iOS };
                if (fileLayout == PS2) return new[] { Platform.PS2 };
                if (fileLayout == PSP) return new[] { Platform.PSP };
                return new Platform[0];
            }

            /// <summary>
            /// Gets a value indicating whether the given file layout is compatible with the given platform.
            /// </summary>
            public static bool IsCompatibleWith(FileLayout fileLayout, Platform platform)
            {
                return GetCompatiblePlatforms(fileLayout).Any(p => p == platform);
            }
        }
    }
}
