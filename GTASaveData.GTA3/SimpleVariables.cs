using System;
using System.Diagnostics;
using System.Numerics;
using GTASaveData.Types;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// Miscelllaneous variables saved in a GTA3 save file.
    /// </summary>
    [SaveData]
    public partial class SimpleVariables : SaveDataObject
    {
        private string m_lastMissionPassedName;
        private SystemTime m_timeStamp;
        private int m_sizeOfGameInBytes;
        private Level m_currLevel;
        private Vector3 m_cameraPosition;
        private int m_millisecondsPerGameMinute;
        private uint m_lastClockTick;
        private byte m_gameClockHours;
        private byte m_gameClockMinutes;
        private short m_currPadMode;
        private uint m_timeInMilliseconds;
        private float m_timeScale;
        private float m_timeStep;
        private float m_timeStepNonClipped;
        private uint m_frameCounter;
        private float m_timeStep2;
        private float m_framesPerUpdate;
        private float m_timeScale2;
        private WeatherType m_oldWeatherType;
        private WeatherType m_newWeatherType;
        private WeatherType m_forcedWeatherType;
        private float m_weatherInterpolationValue;
        private int m_prefsMusicVolume;
        private int m_prefsSfxVolume;
        private bool m_prefsUseVibration;
        private bool m_prefsStereoMono;
        private RadioStation m_prefsRadioStation;
        private int m_prefsBrightness;
        private bool m_prefsShowSubtitles;
        private Language m_prefsLanguage;
        private bool m_prefsUseWideScreen;
        private bool m_blurOn;
        private Date m_compileDateAndTime;
        private int m_weatherTypeInList;
        private CameraMode m_cameraCarZoomIndicator;
        private CameraMode m_cameraPedZoomIndicator;
        private QuickSaveState m_isQuickSave;
        private bool m_cheatedFlag;

        /// <summary>
        /// The name of the last mission passed; the name of the save as shown in-game.
        /// </summary>
        /// <remarks>
        /// Not available on PS2. Name is a GXT key if prefixed by \uFFFF on Android and iOS only.
        /// </remarks>
        public string LastMissionPassedName
        {
            get { return m_lastMissionPassedName; }
            set { m_lastMissionPassedName = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The time this save was created or modified by the game.
        /// </summary>
        public SystemTime TimeStamp
        {
            get { return m_timeStamp; }
            set { m_timeStamp = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The total number of bytes in each block of the save file.
        /// </summary>
        /// <remarks>
        /// This value is pretty much meaningless; it is written to the save file and never read back.
        /// It's meant to indicate the total number of bytes in the save file excluding the 4-byte
        /// checksum and the 4-byte 'size' values affixed to the beginning of each data block, and
        /// is used for size-checking to ensure the save file is valid.
        /// </remarks>
        public int SizeOfGameInBytes
        {
            get { return m_sizeOfGameInBytes; }
            set { m_sizeOfGameInBytes = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The current island (level) that the game is saved on.
        /// </summary>
        /// <remarks>
        /// Pretty much useless.
        /// </remarks>
        public Level CurrentLevel
        {
            get { return m_currLevel; }
            set { m_currLevel = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The position of the camera in the game world.
        /// </summary>
        /// <remarks>
        /// Useless in the vanilla game.
        /// </remarks>
        public Vector3 CameraPosition
        {
            get { return m_cameraPosition; }
            set { m_cameraPosition = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The number of milliseconds in one game minute. Use this to control
        /// how fast the clock ticks.
        /// </summary>
        public int MillisecondsPerGameMinute
        {
            get { return m_millisecondsPerGameMinute; }
            set { m_millisecondsPerGameMinute = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The last timer tick value. Should be equal or close to the value of
        /// <see cref="TimeInMilliseconds"/>.
        /// </summary>
        /// <remarks>
        /// The game will act weird if this value is larger than 2147483648 (MAX_INT).
        /// </remarks>
        public uint LastClockTick
        {
            get { return m_lastClockTick; }
            set { m_lastClockTick = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The hour value of the on-screen clock.
        /// </summary>
        public byte GameClockHours
        {
            get { return m_gameClockHours; }
            set { m_gameClockHours = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The minute value of the on-screen clock.
        /// </summary>
        public byte GameClockMinutes
        {
            get { return m_gameClockMinutes; }
            set { m_gameClockMinutes = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The current controller configuration.
        /// </summary>
        /// <remarks>
        /// I think this field is only meaningful on PS2.
        /// </remarks>
        public short CurrPadMode
        {
            get { return m_currPadMode; }
            set { m_currPadMode = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The number of milliseconds passed since the start of the story mode.
        /// </summary>
        /// <remarks>
        /// The game will act weird if this value is larger than 2147483648 (MAX_INT).
        /// This value is sometimes referred to as the Global Timer.
        /// </remarks>
        public uint TimeInMilliseconds
        {
            get { return m_timeInMilliseconds; }
            set { m_timeInMilliseconds = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Animation speed scale factor.
        /// </summary>
        /// <remarks>
        /// This field is useless. Setting this field has no effect in the vanilla game
        /// as it always gets overriden when the game loads.
        /// </remarks>
        public float TimeScale
        {
            get { return m_timeScale; }
            set { m_timeScale = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Game timer scale factor.
        /// </summary>
        /// <remarks>
        /// This field is useless. Setting this field has no effect in the vanilla game
        /// as it always gets overriden when the game loads.
        /// </remarks>
        public float TimeStep
        {
            get { return m_timeStep; }
            set { m_timeStep = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Related to <see cref="TimeStep"/>.
        /// </summary>
        /// <remarks>
        /// This field is useless. Setting this field has no effect in the vanilla game
        /// as it always gets overriden when the game loads.
        /// </remarks>
        public float TimeStepNonClipped
        {
            get { return m_timeStepNonClipped; }
            set { m_timeStepNonClipped = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The number of frames rendered since the story mode began.
        /// </summary>
        public uint FrameCounter
        {
            get { return m_frameCounter; }
            set { m_frameCounter = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Useless value that is not used by the game.
        /// </summary>
        public float TimeStep2
        {
            get { return m_timeStep2; }
            set { m_timeStep2 = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Useless value that is not used by the game.
        /// </summary>
        public float FramesPerUpdate
        {
            get { return m_framesPerUpdate; }
            set { m_framesPerUpdate = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Useless value that is not used by the game.
        /// </summary>
        public float TimeScale2
        {
            get { return m_timeScale2; }
            set { m_timeScale2 = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The previous weather type in the weather cycle.
        /// </summary>
        /// <remarks>
        /// Changing this value doesn't actually affect the weather.
        /// Set <see cref="ForcedWeatherType"/> or <see cref="WeatherTypeInList"/>
        /// to change the weather.
        /// </remarks>
        public WeatherType OldWeatherType
        {
            get { return m_oldWeatherType; }
            set { m_oldWeatherType = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The next weather type in the weather cycle.
        /// </summary>
        /// <remarks>
        /// Changing this value doesn't actually affect the weather.
        /// Set <see cref="ForcedWeatherType"/> or <see cref="WeatherTypeInList"/>
        /// to change the weather.
        /// </remarks>
        public WeatherType NewWeatherType
        {
            get { return m_newWeatherType; }
            set { m_newWeatherType = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Overrides the weather cycle and forces a specific weather type.
        /// </summary>
        public WeatherType ForcedWeatherType
        {
            get { return m_forcedWeatherType; }
            set { m_forcedWeatherType = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The current blend level between the previous and next weather type.
        /// </summary>
        /// <remarks>
        /// Changing this value doesn't actually affect the weather.
        /// Set <see cref="ForcedWeatherType"/> or <see cref="WeatherTypeInList"/>
        /// to change the weather.
        /// </remarks>
        public float WeatherInterpolation
        {
            get { return m_weatherInterpolationValue; }
            set { m_weatherInterpolationValue = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The radio volume.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public int MusicVolume
        {
            get { return m_prefsMusicVolume; }
            set { m_prefsMusicVolume = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The game environment volume.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public int SfxVolume
        {
            get { return m_prefsSfxVolume; }
            set { m_prefsSfxVolume = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable or disable controller vibration.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public bool UseVibration
        {
            get { return m_prefsUseVibration; }
            set { m_prefsUseVibration = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Select stereo (false) or mono (true) audio output.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public bool UseMono
        {
            get { return m_prefsStereoMono; }
            set { m_prefsStereoMono = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Current radio station selection in the pause menu. Absolutely useless.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public RadioStation RadioStation
        {
            get { return m_prefsRadioStation; }
            set { m_prefsRadioStation = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The display brightness value.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public int Brightness
        {
            get { return m_prefsBrightness; }
            set { m_prefsBrightness = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable or disable mission dialogue subtitles.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public bool ShowSubtitles
        {
            get { return m_prefsShowSubtitles; }
            set { m_prefsShowSubtitles = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Select the game language. The corresponding GXT file must be present in the
        /// game directory or the game will crash.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public Language Language
        {
            get { return m_prefsLanguage; }
            set { m_prefsLanguage = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable or disable wide screen mode.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public bool UseWideScreen
        {
            get { return m_prefsUseWideScreen; }
            set { m_prefsUseWideScreen = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Enable or disable the 'trails' effect.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        public bool Trails
        {
            get { return m_blurOn; }
            set { m_blurOn = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Game executable compilation timestamp. Useless value and only set on PS2 saves.
        /// </summary>
        public Date CompileDateAndTime
        {
            get { return m_compileDateAndTime; }
            set { m_compileDateAndTime = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// The current index in the weather cycle (0-63).
        /// </summary>
        /// <remarks>
        /// The game's weather cycle is hardcoded as 64 weather types. The next
        /// weather type in the sequence begins at the top of the hour.
        /// </remarks>
        public int WeatherTypeInList
        {
            get { return m_weatherTypeInList; }
            set { m_weatherTypeInList = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// In-car camera position.
        /// </summary>
        public CameraMode CameraModeInCar
        {
            get { return m_cameraCarZoomIndicator; }
            set { m_cameraCarZoomIndicator = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// On-foot camera position.
        /// </summary>
        /// <remarks>
        /// Only the following values are valid:
        /// <see cref="CameraMode.Near"/>,
        /// <see cref="CameraMode.Middle"/>,
        /// <see cref="CameraMode.Far"/>
        /// </remarks>
        public CameraMode CameraModeOnFoot
        {
            get { return m_cameraPedZoomIndicator; }
            set { m_cameraPedZoomIndicator = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Indicates whether this is an autosaved game.
        /// </summary>
        /// <remarks>
        /// Only present on the mobile version and Definitive Edition.
        /// </remarks>
        public QuickSaveState IsQuickSave
        {
            get { return m_isQuickSave; }
            set { m_isQuickSave = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Indicates whether cheats have been used on this game.
        /// </summary>
        /// <remarks>
        /// Only present on the Definitive Edition.
        /// </remarks>
        public bool CheatedFlag
        {
            get { return m_cheatedFlag; }
            set { m_cheatedFlag = value; OnPropertyChanged(); }
        }

        public SimpleVariables()
        {
            m_lastMissionPassedName = "";
            m_timeStamp = SystemTime.MinValue;
            m_compileDateAndTime = Date.MinValue;
            m_cameraPosition = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            if (p.IsDE)
            {
                int titleSize = buf.ReadInt32();
                Debug.Assert(titleSize < 8, "Title is longer than a GXT key!");
                m_lastMissionPassedName = buf.ReadChars(titleSize);
            }
            else
            {
                if (!p.IsPS2)
                {
                    m_lastMissionPassedName = buf.ReadChars(p.LastMissionPassedNameLength, unicode: true);
                }
                if (p.IsPC || p.IsXbox)
                {
                    m_timeStamp = buf.ReadStruct<SystemTime>();
                }
            }
            m_sizeOfGameInBytes = buf.ReadInt32();
            m_currLevel = (Level) buf.ReadInt32();
            m_cameraPosition = buf.ReadStruct<Vector3>();
            m_millisecondsPerGameMinute = buf.ReadInt32();
            m_lastClockTick = buf.ReadUInt32();
            m_gameClockHours = buf.ReadByte();
            if (!p.IsDE) buf.Align4();
            m_gameClockMinutes = buf.ReadByte();
            if (!p.IsDE) buf.Align4();
            m_currPadMode = buf.ReadInt16();
            if (!p.IsDE) buf.Align4();
            m_timeInMilliseconds = buf.ReadUInt32();
            m_timeScale = buf.ReadFloat();
            m_timeStep = buf.ReadFloat();
            m_timeStepNonClipped = buf.ReadFloat();
            m_frameCounter = buf.ReadUInt32();
            m_timeStep2 = buf.ReadFloat();
            m_framesPerUpdate = buf.ReadFloat();
            m_timeScale2 = buf.ReadFloat();
            m_oldWeatherType = (WeatherType) buf.ReadInt16();
            if (!p.IsDE) buf.Align4();
            m_newWeatherType = (WeatherType) buf.ReadInt16();
            if (!p.IsDE) buf.Align4();
            m_forcedWeatherType = (WeatherType) buf.ReadInt16();
            if (!p.IsDE) buf.Align4();
            m_weatherInterpolationValue = buf.ReadFloat();
            if (p.IsPS2)
            {
                m_prefsMusicVolume = buf.ReadInt32();
                m_prefsSfxVolume = buf.ReadInt32();
                if (!p.IsPS2AU)
                {
                    m_currPadMode = buf.ReadInt16();  // duplicate of m_currPadMode
                    buf.Align4();
                }
                m_prefsUseVibration = buf.ReadBool();
                buf.Align4();
                m_prefsStereoMono = buf.ReadBool();
                buf.Align4();
                m_prefsRadioStation = (RadioStation) buf.ReadByte();
                buf.Align4();
                m_prefsBrightness = buf.ReadInt32();
                if (!p.IsPS2AU)
                {
                    m_blurOn = buf.ReadBool();        // duplicate of BlurOn
                    buf.Align4();
                }
                m_prefsShowSubtitles = buf.ReadBool();
                buf.Align4();
                m_prefsLanguage = (Language) buf.ReadInt32();
                m_prefsUseWideScreen = buf.ReadBool();
                buf.Align4();
                m_currPadMode = buf.ReadInt16();      // duplicate of m_currPadMode
                buf.Align4();
                m_blurOn = buf.ReadBool();
                buf.Align4();
            }
            m_compileDateAndTime = buf.ReadStruct<Date>();
            m_weatherTypeInList = buf.ReadInt32();
            if (p.IsDE)
            {
                m_cameraCarZoomIndicator = (CameraMode) buf.ReadInt32();
                m_cameraPedZoomIndicator = (CameraMode) buf.ReadInt32();
            }
            else
            {
                // TODO: param to toggle float or int read
                m_cameraCarZoomIndicator = (CameraMode) (int) buf.ReadFloat();
                m_cameraPedZoomIndicator = (CameraMode) (int) buf.ReadFloat();
            }
            if (p.IsMobile || p.IsDE)
            {
                m_isQuickSave = (QuickSaveState) buf.ReadInt32();
            }
            if (p.IsDE)
            {
                _ = buf.ReadBytes(3);   // unused
                m_cheatedFlag = buf.ReadBool();
            }

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            if (p.IsDE)
            {
                int len = Math.Min(m_lastMissionPassedName.Length, 7) + 1;
                buf.Write(len);
                buf.Write(m_lastMissionPassedName, len);
            }
            else
            {
                if (!p.IsPS2) buf.Write($"{m_lastMissionPassedName}\0", p.LastMissionPassedNameLength, unicode: true, zeroTerminate: false);
                if (p.IsPC || p.IsXbox) buf.Write(m_timeStamp);
            }
            buf.Write(m_sizeOfGameInBytes);
            buf.Write((int) m_currLevel);
            buf.Write(m_cameraPosition);
            buf.Write(m_millisecondsPerGameMinute);
            buf.Write(m_lastClockTick);
            buf.Write(m_gameClockHours);
            if (!p.IsDE) buf.Align4();
            buf.Write(m_gameClockMinutes);
            if (!p.IsDE) buf.Align4();
            buf.Write(m_currPadMode);
            if (!p.IsDE) buf.Align4();
            buf.Write(m_timeInMilliseconds);
            buf.Write(m_timeScale);
            buf.Write(m_timeStep);
            buf.Write(m_timeStepNonClipped);
            buf.Write(m_frameCounter);
            buf.Write(m_timeStep2);
            buf.Write(m_framesPerUpdate);
            buf.Write(m_timeScale2);
            buf.Write((short) m_oldWeatherType);
            if (!p.IsDE) buf.Align4();
            buf.Write((short) m_newWeatherType);
            if (!p.IsDE) buf.Align4();
            buf.Write((short) m_forcedWeatherType);
            if (!p.IsDE) buf.Align4();
            buf.Write(m_weatherInterpolationValue);
            if (p.IsPS2)
            {
                buf.Write(m_prefsMusicVolume);
                buf.Write(m_prefsSfxVolume);
                if (!p.IsPS2AU)
                {
                    buf.Write(m_currPadMode);
                    buf.Align4();
                }
                buf.Write(m_prefsUseVibration);
                buf.Align4();
                buf.Write(m_prefsStereoMono);
                buf.Align4();
                buf.Write((byte) m_prefsRadioStation);
                buf.Align4();
                buf.Write(m_prefsBrightness);
                if (!p.IsPS2AU)
                {
                    buf.Write(m_blurOn);
                    buf.Align4();
                }
                buf.Write(m_prefsShowSubtitles);
                buf.Align4();
                buf.Write((int) m_prefsLanguage);
                buf.Write(m_prefsUseWideScreen);
                buf.Align4();
                buf.Write(m_currPadMode);
                buf.Align4();
                buf.Write(m_blurOn);
                buf.Align4();
            }
            buf.Write(m_compileDateAndTime.Second);
            buf.Write(m_compileDateAndTime.Minute);
            buf.Write(m_compileDateAndTime.Hour);
            buf.Write(m_compileDateAndTime.Day);
            buf.Write(m_compileDateAndTime.Month);
            buf.Write(m_compileDateAndTime.Year);
            buf.Write(m_weatherTypeInList);
            if (p.IsDE)
            {
                buf.Write((int) m_cameraCarZoomIndicator);
                buf.Write((int) m_cameraPedZoomIndicator);
            }
            else
            {
                buf.Write((float) m_cameraCarZoomIndicator);     // stored as a float for some reason
                buf.Write((float) m_cameraPedZoomIndicator);    // stored as a float for some reason
            }
            if (p.IsMobile || p.IsDE) buf.Write((int) m_isQuickSave);
            if (p.IsDE)
            {
                buf.Write((short) 0);
                buf.Write((byte) 0);
                buf.Write(m_cheatedFlag);
            }

            Debug.Assert(buf.Offset == SizeOf<SimpleVariables>(p));
        }

        protected override int GetSize(SerializationParams prm)
        {
            // TODO: update this!! compute size and check against hardcoded size in test
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (p.IsDE)
            {
                return 0x7A + Math.Min(m_lastMissionPassedName.Length, 7) + 1;
            }

            if (p.IsPS2AU) return 0xA8;
            if (p.IsPS2) return 0xB0;
            if (p.IsMobile) return 0xB0;
            if (p.IsPC || p.IsXbox) return 0xBC;

            throw SizeNotDefined(p);
        }
    }
}
