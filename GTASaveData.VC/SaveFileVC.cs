using GTASaveData.Extensions;
using GTASaveData.Interfaces;
using GTASaveData.Types;
using System;
using System.Diagnostics;
using System.IO;

namespace GTASaveData.VC
{
    /// <summary>
    /// Represents a saved <i>Grand Theft Auto: Vice City</i> game.
    /// </summary>
    public class SaveFileVC : SaveFileGTA3VC<VCSaveParams>, ISaveFile,
        IEquatable<SaveFileVC>, IDeepClonable<SaveFileVC>
    {
        public const int MaxNumPaddingBlocks = 4;
        private const int NumOuterBlocks = 23;
        private const int DataSize = 0x31400;

        private SimpleVariables m_simpleVars;
        private Dummy m_scripts;
        private PedPool m_pedPool;
        private Dummy m_garages;
        private Dummy m_gameLogic;
        private Dummy m_vehiclePool;
        private ObjectPool m_objectPool;
        private Dummy m_paths;
        private Dummy m_cranes;
        private Dummy m_pickups;
        private Dummy m_phoneInfo;
        private Dummy m_restartPoints;
        private Dummy m_radarBlips;
        private Dummy m_zones;
        private Dummy m_gangs;
        private CarGeneratorData m_carGenerators;
        private Dummy m_particleObjects;
        private Dummy m_audioScriptObjects;
        private Dummy m_scriptPaths;
        private Dummy m_playerInfo;
        private Stats m_stats;
        private Dummy m_setPieces;
        private Dummy m_streaming;
        private Dummy m_pedType;

        public SimpleVariables SimpleVars
        {
            get { return m_simpleVars; }
            set { m_simpleVars = value; OnPropertyChanged(); }
        }

        public Dummy Scripts
        {
            get { return m_scripts; }
            set { m_scripts = value; OnPropertyChanged(); }
        }

        public PedPool PedPool
        {
            get { return m_pedPool; }
            set { m_pedPool = value; OnPropertyChanged(); }
        }

        public Dummy Garages
        {
            get { return m_garages; }
            set { m_garages = value; OnPropertyChanged(); }
        }

        public Dummy GameLogic
        {
            get { return m_gameLogic; }
            set { m_gameLogic = value; OnPropertyChanged(); }
        }

        public Dummy Vehicles
        {
            get { return m_vehiclePool; }
            set { m_vehiclePool = value; OnPropertyChanged(); }
        }

        public ObjectPool Objects
        {
            get { return m_objectPool; }
            set { m_objectPool = value; OnPropertyChanged(); }
        }

        public Dummy Paths
        {
            get { return m_paths; }
            set { m_paths = value; OnPropertyChanged(); }
        }

        public Dummy Cranes
        {
            get { return m_cranes; }
            set { m_cranes = value; OnPropertyChanged(); }
        }

        public Dummy Pickups
        {
            get { return m_pickups; }
            set { m_pickups = value; OnPropertyChanged(); }
        }

        public Dummy PhoneInfo
        {
            get { return m_phoneInfo; }
            set { m_phoneInfo = value; OnPropertyChanged(); }
        }

        public Dummy RestartPoints
        {
            get { return m_restartPoints; }
            set { m_restartPoints = value; OnPropertyChanged(); }
        }

        public Dummy RadarBlips
        {
            get { return m_radarBlips; }
            set { m_radarBlips = value; OnPropertyChanged(); }
        }

        public Dummy Zones
        {
            get { return m_zones; }
            set { m_zones = value; OnPropertyChanged(); }
        }

        public Dummy Gangs
        {
            get { return m_gangs; }
            set { m_gangs = value; OnPropertyChanged(); }
        }

        public CarGeneratorData CarGenerators
        {
            get { return m_carGenerators; }
            set { m_carGenerators = value; OnPropertyChanged(); }
        }

        public Dummy ParticleObjects
        {
            get { return m_particleObjects; }
            set { m_particleObjects = value; OnPropertyChanged(); }
        }

        public Dummy AudioScriptObjects
        {
            get { return m_audioScriptObjects; }
            set { m_audioScriptObjects = value; OnPropertyChanged(); }
        }

        public Dummy ScriptPaths
        {
            get { return m_scriptPaths; }
            set { m_scriptPaths = value; OnPropertyChanged(); }
        }

        public Dummy PlayerInfo
        {
            get { return m_playerInfo; }
            set { m_playerInfo = value; OnPropertyChanged(); }
        }

        public Stats Stats
        {
            get { return m_stats; }
            set { m_stats = value; OnPropertyChanged(); }
        }

        public Dummy SetPieces
        {
            get { return m_setPieces; }
            set { m_setPieces = value; OnPropertyChanged(); }
        }

        public Dummy Streaming
        {
            get { return m_streaming; }
            set { m_streaming = value; OnPropertyChanged(); }
        }

        public Dummy PedTypeInfo
        {
            get { return m_pedType; }
            set { m_pedType = value; OnPropertyChanged(); }
        }

        public string Title
        {
            get { return SimpleVars.LastMissionPassedName; }
            set { SimpleVars.LastMissionPassedName = value; OnPropertyChanged(); }
        }

        public DateTime TimeStamp
        {
            get { return (DateTime) SimpleVars.TimeStamp; }
            set { SimpleVars.TimeStamp = new SystemTime(value); OnPropertyChanged(); }
        }

        public static bool TryGetFileLayout(string path, out FileLayout t)
        {
            if (File.Exists(path))
            {
                FileInfo info = new FileInfo(path);
                if (info.Length > MaxFileSize)
                {
                    goto Fail;
                }

                byte[] data = File.ReadAllBytes(path);
                return TryGetFileLayout(data, out t);
            }

        Fail:
            t = FileLayout.Default;
            return false;
        }

        public static bool TryGetFileLayout(byte[] buf, out FileLayout t)
        {
            return new SaveFileVC().DetectFileLayout(buf, out t);
        }

        public static bool TryLoad(string path, out SaveFileVC saveFile)
        {
            return TryLoad(path, FileLayout.Default, out saveFile);
        }

        public static bool TryLoad(string path, FileLayout t, out SaveFileVC saveFile)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            try
            {
                saveFile = Load(path, t);
                return true;
            }
            catch (Exception e)
            {
                if (!(e is InvalidDataException && e is SerializationException))
                {
                    throw;
                }
            }

            saveFile = null;
            return false;
        }

        public static bool TryLoad(string path, VCSaveParams param, out SaveFileVC saveFile)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            if (param == null) throw new ArgumentNullException(nameof(param));

            try
            {
                saveFile = Load(path, param);
                return true;
            }
            catch (Exception e)
            {
                if (!(e is InvalidDataException && e is SerializationException))
                {
                    throw;
                }
            }

            saveFile = null;
            return false;
        }

        public static bool TryLoad(byte[] buf, VCSaveParams param, out SaveFileVC saveFile)
        {
            if (buf == null) throw new ArgumentNullException(nameof(buf));
            if (param == null) throw new ArgumentNullException(nameof(param));

            try
            {
                saveFile = Load(buf, param);
                return true;
            }
            catch (Exception e)
            {
                if (!(e is InvalidDataException && e is SerializationException))
                {
                    throw;
                }
            }

            saveFile = null;
            return false;
        }

        public static SaveFileVC Load(string path)
        {
            return Load(path, FileLayout.Default);
        }

        public static SaveFileVC Load(string path, FileLayout t)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            if (t == FileLayout.Default)
            {
                if (!TryGetFileLayout(path, out t))
                {
                    throw new InvalidDataException("Unable to detect file layout!");      // TODO: strings.resx
                }
            }

            VCSaveParams param = VCSaveParams.GetDefaults(t)
                ?? throw new InvalidDataException($"Invalid file layout! ({t})");

            return LoadFromFile<SaveFileVC>(path, param, out _);
        }

        public static SaveFileVC Load(string path, VCSaveParams param)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            if (param == null) throw new ArgumentNullException(nameof(param));

            return LoadFromFile<SaveFileVC>(path, param, out _);
        }

        public static SaveFileVC Load(byte[] buf, VCSaveParams param)
        {
            if (buf == null) throw new ArgumentNullException(nameof(buf));
            if (param == null) throw new ArgumentNullException(nameof(param));

            SaveFileVC s = new SaveFileVC { Params = param };
            Serializer.Read(s, buf, param);

            return s;
        }

        public SaveFileVC()
            : base(Game.VC)
        {
            SimpleVars = new SimpleVariables();
            Scripts = new Dummy();
            PedPool = new PedPool();
            Garages = new Dummy();
            GameLogic = new Dummy();
            Vehicles = new Dummy();
            Objects = new ObjectPool();
            Paths = new Dummy();
            Cranes = new Dummy();
            Pickups = new Dummy();
            PhoneInfo = new Dummy();
            RestartPoints = new Dummy();
            RadarBlips = new Dummy();
            Zones = new Dummy();
            Gangs = new Dummy();
            CarGenerators = new CarGeneratorData();
            ParticleObjects = new Dummy();
            AudioScriptObjects = new Dummy();
            ScriptPaths = new Dummy();
            PlayerInfo = new Dummy();
            Stats = new Stats();
            SetPieces = new Dummy();
            Streaming = new Dummy();
            PedTypeInfo = new Dummy();
        }

        public SaveFileVC(SaveFileVC other)
            : base(Game.VC)
        {
            SimpleVars = new SimpleVariables(other.SimpleVars);
            Scripts = new Dummy(other.Scripts);
            PedPool = new PedPool(other.PedPool);
            Garages = new Dummy(other.Garages);
            GameLogic = new Dummy(other.GameLogic);
            Vehicles = new Dummy(other.Vehicles);
            Objects = new ObjectPool(other.Objects);
            Paths = new Dummy(other.Paths);
            Cranes = new Dummy(other.Cranes);
            Pickups = new Dummy(other.Pickups);
            PhoneInfo = new Dummy(other.PhoneInfo);
            RestartPoints = new Dummy(other.RestartPoints);
            RadarBlips = new Dummy(other.RadarBlips);
            Zones = new Dummy(other.Zones);
            Gangs = new Dummy(other.Gangs);
            CarGenerators = new CarGeneratorData(other.CarGenerators);
            ParticleObjects = new Dummy(other.ParticleObjects);
            AudioScriptObjects = new Dummy(other.AudioScriptObjects);
            ScriptPaths = new Dummy(other.ScriptPaths);
            PlayerInfo = new Dummy(other.PlayerInfo);
            Stats = new Stats(other.Stats);
            SetPieces = new Dummy(other.SetPieces);
            Streaming = new Dummy(other.Streaming);
            PedTypeInfo = new Dummy(other.PedTypeInfo);
        }

        protected override void Load(DataBuffer file)
        {
            int dataSize = 0;

            dataSize += FillWorkBuffer(file);
            SimpleVars = WorkBuff.ReadObject<SimpleVariables>();
            Scripts = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); PedPool = ReadBlock<PedPool>();
            dataSize += FillWorkBuffer(file); Garages = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); GameLogic = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Vehicles = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Objects = ReadBlock<ObjectPool>();
            dataSize += FillWorkBuffer(file); Paths = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Cranes = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Pickups = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); PhoneInfo = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); RestartPoints = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); RadarBlips = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Zones = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Gangs = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); CarGenerators = ReadBlock<CarGeneratorData>();
            dataSize += FillWorkBuffer(file); ParticleObjects = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); AudioScriptObjects = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); ScriptPaths = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); PlayerInfo = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Stats = ReadBlock<Stats>();
            dataSize += FillWorkBuffer(file); SetPieces = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); Streaming = ReadBlock<Dummy>();
            dataSize += FillWorkBuffer(file); PedTypeInfo = ReadBlock<Dummy>();

            // Skip over padding
            int numPaddingBlocks = 0;
            while (file.Position < file.Length - 4)
            {
                dataSize += FillWorkBuffer(file);
                numPaddingBlocks++;
            }

            // Size checks
            int expectedDataSize = DataSize;
            int expectedFileSize = expectedDataSize + ((NumOuterBlocks + numPaddingBlocks) * sizeof(int)) + sizeof(int);
            Debug.Assert(expectedDataSize == dataSize);
            Debug.Assert(expectedFileSize == file.Length);
            Debug.WriteLine("Load successful!");
        }

        protected override void Save(DataBuffer file)
        {
            int dataSize = 0;
            int size;

            WorkBuff.Reset();
            CheckSum = 0;
            SimpleVars.SizeOfGameInBytes = DataSize + 1;

            WorkBuff.Write(SimpleVars);
            WriteBlock(Scripts); dataSize += FlushWorkBuffer(file);
            WriteBlock(PedPool); dataSize += FlushWorkBuffer(file);
            WriteBlock(Garages); dataSize += FlushWorkBuffer(file);
            WriteBlock(GameLogic); dataSize += FlushWorkBuffer(file);
            WriteBlock(Vehicles); dataSize += FlushWorkBuffer(file);
            WriteBlock(Objects); dataSize += FlushWorkBuffer(file);
            WriteBlock(Paths); dataSize += FlushWorkBuffer(file);
            WriteBlock(Cranes); dataSize += FlushWorkBuffer(file);
            WriteBlock(Pickups); dataSize += FlushWorkBuffer(file);
            WriteBlock(PhoneInfo); dataSize += FlushWorkBuffer(file);
            WriteBlock(RestartPoints); dataSize += FlushWorkBuffer(file);
            WriteBlock(RadarBlips); dataSize += FlushWorkBuffer(file);
            WriteBlock(Zones); dataSize += FlushWorkBuffer(file);
            WriteBlock(Gangs); dataSize += FlushWorkBuffer(file);
            WriteBlock(CarGenerators); dataSize += FlushWorkBuffer(file);
            WriteBlock(ParticleObjects); dataSize += FlushWorkBuffer(file);
            WriteBlock(AudioScriptObjects); dataSize += FlushWorkBuffer(file);
            WriteBlock(ScriptPaths); dataSize += FlushWorkBuffer(file);
            WriteBlock(PlayerInfo); dataSize += FlushWorkBuffer(file);
            WriteBlock(Stats); dataSize += FlushWorkBuffer(file);
            WriteBlock(SetPieces); dataSize += FlushWorkBuffer(file);
            WriteBlock(Streaming); dataSize += FlushWorkBuffer(file);
            WriteBlock(PedTypeInfo); dataSize += FlushWorkBuffer(file);

            int numPaddingBlocks = 0;
            for (int i = 0; i < MaxNumPaddingBlocks; i++)
            {
                size = (SimpleVars.SizeOfGameInBytes - dataSize - 1) & 0x7FFFFFFC;
                if (size > Params.WorkBufferSize)
                {
                    size = Params.WorkBufferSize;
                }
                if (size > 4)
                {
                    WorkBuff.Reset();
                    WorkBuff.Pad(size);
                    dataSize += FlushWorkBuffer(file);
                    numPaddingBlocks++;
                }
            }

            file.Write(CheckSum);

            // Size checks
            int expectedDataSize = DataSize;
            int expectedFileSize = expectedDataSize + ((NumOuterBlocks + numPaddingBlocks) * sizeof(int)) + sizeof(int);
            Debug.Assert(expectedDataSize == dataSize);
            Debug.Assert(expectedFileSize == file.Length);
            Debug.WriteLine("Save successful!");
        }

        protected override bool DetectFileLayout(byte[] data, out FileLayout t)
        {
            bool isMobile = false;

            int saveSizeOffset = data.FindFirst(BitConverter.GetBytes(DataSize + 1));
            int saveSizeOffsetJP = data.FindFirst(BitConverter.GetBytes(DataSize));
            int scrOffset = data.FindFirst("SCR\0".GetAsciiBytes());

            if ((saveSizeOffset < 0 && saveSizeOffsetJP < 0) || scrOffset < 0)
            {
                goto DetectionFailed;
            }

            if (saveSizeOffset == 0x34)
            {
                t = FileLayouts.PS2;
                return true;
            }
            else if (saveSizeOffset == 0x40)
            {
                isMobile = true;
            }
            else if (saveSizeOffset == 0x44)
            {
                if (scrOffset == 0xEC)
                {
                    t = FileLayouts.PC;
                    return true;
                }
                else if (scrOffset == 0xF0)
                {
                    t = FileLayouts.PC_Steam;
                    return true;
                }
            }
            else if (saveSizeOffset == 0x150)
            {
                t = FileLayouts.Xbox;
                return true;
            }

            int sizeOfPlayerPed;
            using (DataBuffer s = new DataBuffer(data))
            {
                int block0Size = s.ReadInt32();
                if (block0Size > s.Length) goto DetectionFailed;
                s.Skip(block0Size + sizeof(int));
                int sizeOfPedPool = DataBuffer.Align4(s.ReadInt32() - sizeof(int));
                int numPlayerPeds = s.ReadInt32();
                sizeOfPlayerPed = sizeOfPedPool / numPlayerPeds;
            }

            if (isMobile)
            {
                if (sizeOfPlayerPed == 0x754)
                {
                    t = FileLayouts.iOS;
                    return true;
                }
                else if (sizeOfPlayerPed == 0x75C)
                {
                    t = FileLayouts.Android;
                    return true;
                }
            }

        DetectionFailed:
            t = FileLayout.Default;
            return false;
        }

        protected override int GetSize(SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            int size = 0;

            // data blocks
            size += SizeOf(SimpleVars, prm);
            size += SizeOf(Scripts, prm) + sizeof(int);
            size += SizeOf(PedPool, prm) + sizeof(int);
            size += SizeOf(Garages, prm) + sizeof(int);
            size += SizeOf(GameLogic, prm) + sizeof(int);
            size += SizeOf(Vehicles, prm) + sizeof(int);
            size += SizeOf(Objects, prm) + sizeof(int);
            size += SizeOf(Paths, prm) + sizeof(int);
            size += SizeOf(Cranes, prm) + sizeof(int);
            size += SizeOf(Pickups, prm) + sizeof(int);
            size += SizeOf(PhoneInfo, prm) + sizeof(int);
            size += SizeOf(RestartPoints, prm) + sizeof(int);
            size += SizeOf(RadarBlips, prm) + sizeof(int);
            size += SizeOf(Zones, prm) + sizeof(int);
            size += SizeOf(Gangs, prm) + sizeof(int);
            size += SizeOf(CarGenerators, prm) + sizeof(int);
            size += SizeOf(ParticleObjects, prm) + sizeof(int);
            size += SizeOf(AudioScriptObjects, prm) + sizeof(int);
            size += SizeOf(ScriptPaths, prm) + sizeof(int);
            size += SizeOf(PlayerInfo, prm) + sizeof(int);
            size += SizeOf(Stats, prm) + sizeof(int);
            size += SizeOf(SetPieces, prm) + sizeof(int);
            size += SizeOf(Streaming, prm) + sizeof(int);
            size += SizeOf(PedTypeInfo, prm) + sizeof(int);

            // padding blocks
            int numRemaining = DataSize - size;
            int numPadding = (numRemaining / (p.WorkBufferSize - sizeof(int))) + 1;
            size += numRemaining;

            // "outer" block sizes
            size += sizeof(int) * (NumOuterBlocks + numPadding);

            // checksum
            size += sizeof(int);

            return size;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as SaveFileVC);
        }

        public bool Equals(SaveFileVC other)
        {
            if (other == null)
            {
                return false;
            }

            return SimpleVars.Equals(other.SimpleVars)
                && Scripts.Equals(other.Scripts)
                && PedPool.Equals(other.PedPool)
                && Garages.Equals(other.Garages)
                && GameLogic.Equals(other.GameLogic)
                && Vehicles.Equals(other.Vehicles)
                && Objects.Equals(other.Objects)
                && Paths.Equals(other.Paths)
                && Cranes.Equals(other.Cranes)
                && Pickups.Equals(other.Pickups)
                && PhoneInfo.Equals(other.PhoneInfo)
                && RestartPoints.Equals(other.RestartPoints)
                && RadarBlips.Equals(other.RadarBlips)
                && Zones.Equals(other.Zones)
                && Gangs.Equals(other.Gangs)
                && CarGenerators.Equals(other.CarGenerators)
                && ParticleObjects.Equals(other.ParticleObjects)
                && AudioScriptObjects.Equals(other.AudioScriptObjects)
                && ScriptPaths.Equals(other.ScriptPaths)
                && PlayerInfo.Equals(other.PlayerInfo)
                && Stats.Equals(other.Stats)
                && SetPieces.Equals(other.SetPieces)
                && Streaming.Equals(other.Streaming)
                && PedTypeInfo.Equals(other.PedTypeInfo);
        }

        public SaveFileVC DeepClone()
        {
            return new SaveFileVC(this);
        }

        /// <summary>
        /// Supported <see cref="FileLayout"/>s for Vice City saves.
        /// </summary>
        public static class FileLayouts
        {
            public static readonly FileLayout Android = new FileLayout(nameof(Android));

            public static readonly FileLayout iOS = new FileLayout(nameof(iOS));

            public static readonly FileLayout PC = new FileLayout(nameof(PC));

            public static readonly FileLayout PC_Steam = new FileLayout(nameof(PC_Steam));

            public static readonly FileLayout PS2 = new FileLayout(nameof(PS2));

            public static readonly FileLayout Xbox = new FileLayout(nameof(Xbox));

            public static FileLayout[] GetAll()
            {
                return new FileLayout[] { Android, iOS, PC, PC_Steam, PS2, Xbox };
            }
        }
    }

    public enum DataBlock
    {
        SimpleVars,
        Scripts,
        PedPool,
        Garages,
        GameLogic,
        VehiclePool,
        ObjectPool,
        Paths,
        Cranes,
        Pickups,
        PhoneInfo,
        RestartPoints,
        RadarBlips,
        Zones,
        GangData,
        CarGenerators,
        ParticleObjects,
        AudioScriptObjects,
        ScriptPaths,
        PlayerInfo,
        Stats,
        SetPieces,
        Streaming,
        PedTypeInfo
    }
}
