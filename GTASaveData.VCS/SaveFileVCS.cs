﻿using GTASaveData.Interfaces;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace GTASaveData.VCS
{
    public class SaveFileVCS : SaveFileStories<VCSSaveParams>, ISaveFile,
        IEquatable<SaveFileVCS>, IDeepClonable<SaveFileVCS>
    {
        private const int SizeOfGameInBytes = 0x18000;

        private SimpleVariables m_simpleVars;
        private ScriptData m_scripts;
        private Dummy m_garages;
        private Dummy m_playerInfo;
        private Dummy m_stats;
        private Dummy m_over;

        [JsonIgnore] public bool IsPS2 => Params.IsPS2;
        [JsonIgnore] public bool IsPSP => Params.IsPSP;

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

        public Dummy Garages
        {
            get { return m_garages; }
            set { m_garages = value; OnPropertyChanged(); }
        }

        public Dummy PlayerInfo
        {
            get { return m_playerInfo; }
            set { m_playerInfo = value; OnPropertyChanged(); }
        }

        public Dummy Stats
        {
            get { return m_stats; }
            set { m_stats = value; OnPropertyChanged(); }
        }

        public static SaveFileVCS LoadFromFile(string path, FileLayout t)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            if (t == FileLayout.Default)
            {
                if (!TryGetFileLayout<SaveFileVCS>(path, out t))
                {
                    throw new InvalidDataException("Unable to detect file layout!");
                }
            }

            VCSSaveParams p = VCSSaveParams.GetDefaults(t)
                ?? throw new InvalidDataException($"Invalid file layout! ({t})");

            return LoadFromFile<SaveFileVCS>(path, p, out _);
        }

        public static bool TryLoadFromFile(string path, FileLayout t, out SaveFileVCS saveData)
        {
            if (t == FileLayout.Default)
            {
                if (!TryGetFileLayout<SaveFileVCS>(path, out t))
                {
                    throw new InvalidDataException("Unable to detect file layout!");
                }
            }

            VCSSaveParams p = VCSSaveParams.GetDefaults(t)
                ?? throw new InvalidDataException($"Invalid file layout! ({t})");

            return TryLoadFromFile(path, p, out saveData);
        }

        public static bool TryGetFileLayout(string path, out FileLayout t)
        {
            return TryGetFileLayout<SaveFileVCS>(path, out t);
        }

        public SaveFileVCS()
            : base(Game.VCS)
        {
            SimpleVars = new SimpleVariables();
            Scripts = new ScriptData();
            Garages = new Dummy();
            PlayerInfo = new Dummy();
            Stats = new Dummy();
            m_over = new Dummy();
        }

        public SaveFileVCS(SaveFileVCS other)
            : base(Game.VCS)
        {
            SimpleVars = new SimpleVariables(other.SimpleVars);
            Scripts = new ScriptData(other.Scripts);
            Garages = new Dummy(other.Garages);
            PlayerInfo = new Dummy(other.PlayerInfo);
            Stats = new Dummy(other.Stats);
            m_over = new Dummy(other.m_over);
        }

        protected override void Load(DataBuffer file)
        {
            int totalSize = 0;

            totalSize += Align4(ReadDataBlock(file, "SIMP", out SimpleVariables simp));
            SimpleVars = simp;
            totalSize += Align4(ReadDataBlock(file, "SRPT", out ScriptData srpt));
            Scripts = srpt;
            totalSize += Align4(ReadDataBlock(file, "GRGE", out Dummy grge));
            Garages = grge;
            totalSize += Align4(ReadDataBlock(file, "PLYR", out Dummy plyr));
            PlayerInfo = plyr;
            totalSize += Align4(ReadDataBlock(file, "STAT", out Dummy stat));
            Stats = stat;
            totalSize += Align4(ReadDataBlock(file, "OVER", out Dummy over));
            m_over = over;

            if (IsPS2)
            {
                file.Skip(SizeOfGameInBytes - totalSize);
            }

            Debug.WriteLine("Load successful!");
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
            totalSize += Align4(WriteDataBlock(file, "OVER", m_over));

            if (IsPS2)
            {
                file.Mark();
                totalSize += file.Pad(SizeOfGameInBytes - totalSize - 4);

                CheckSum += file.GetBytesFromMark().Sum(x => x);
                totalSize += file.Write(CheckSum);

                Debug.Assert(totalSize == SizeOfGameInBytes);
            }

            Debug.WriteLine("Save successful!");
        }

        protected override bool DetectFileLayout(byte[] data, out FileLayout fmt)
        {
            const int SimpSizePS2 = 0x104;
            const int SimpSizePSP = 0xC8;

            using (DataBuffer buf = new DataBuffer(data))
            {
                if (buf.Length < 0x1000) goto DetectionFailed;

                string simp = buf.ReadString(4);
                if (simp != "SIMP") goto DetectionFailed;
                int simpSize = buf.ReadInt32();
                int skip = simpSize;
                if (buf.Position + skip > buf.Length) goto DetectionFailed;

                buf.Skip(skip);
                string srpt = buf.ReadString(4);
                if (srpt != "SRPT") goto DetectionFailed;
                int srptSize = buf.ReadInt32();
                skip = srptSize;
                if (buf.Position + skip > buf.Length) goto DetectionFailed;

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
            }

        DetectionFailed:
            fmt = FileLayout.Default;
            return false;
        }

        protected override int GetSize(SerializationParams p)
        {
            if (p is VCSSaveParams param)
            {
                int size = 0;
                size += Align4(SizeOf(SimpleVars, param)) + 8;
                size += Align4(SizeOf(Scripts, param)) + 8;
                size += Align4(SizeOf(Garages, param)) + 8;
                size += Align4(SizeOf(PlayerInfo, param)) + 8;
                size += Align4(SizeOf(Stats, param)) + 8;
                size += Align4(SizeOf(m_over, param)) + 8;

                if (param.IsPS2) size += (SizeOfGameInBytes - size);

                return size;
            }
            throw new InvalidDataException($"The type of SerializationParameters ({p.GetType().Name}) is invalid for this type ({GetType().Name}).");
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as SaveFileVCS);
        }

        public bool Equals(SaveFileVCS other)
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

        public SaveFileVCS DeepClone()
        {
            return new SaveFileVCS(this);
        }

        public static class FileLayouts
        {
            public static readonly FileLayout PS2 = new FileLayout(nameof(PS2));

            public static readonly FileLayout PSP = new FileLayout(nameof(PSP));

            public static FileLayout[] GetAll()
            {
                return new FileLayout[] { PS2, PSP };
            }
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
}