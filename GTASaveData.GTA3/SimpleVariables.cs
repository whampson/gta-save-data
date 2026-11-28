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
        /// <summary>
        /// The name of the last mission passed; the name of the save as shown in-game.
        /// </summary>
        /// <remarks>
        /// Not available on PS2. Name is a GXT key if prefixed by \uFFFF on Android and iOS only.
        /// </remarks>
        private string m_lastMissionPassedName;

        /// <summary>
        /// The time this save was created or modified by the game.
        /// </summary>
        private SystemTime m_timeStamp;

        /// <summary>
        /// The total number of bytes in each block of the save file.
        /// </summary>
        /// <remarks>
        /// This value is pretty much meaningless; it is written to the save file and never read back.
        /// It's meant to indicate the total number of bytes in the save file excluding the 4-byte
        /// checksum and the 4-byte 'size' values affixed to the beginning of each data block, and
        /// is used for size-checking to ensure the save file is valid.
        /// </remarks>
        private int m_sizeOfGameInBytes;

        /// <summary>
        /// The current island (level) that the game is saved on.
        /// </summary>
        /// <remarks>
        /// Pretty much useless.
        /// </remarks>
        [SaveDataPropertyName("CurrentLevel")]
        private Level m_currLevel;

        /// <summary>
        /// The position of the camera in the game world.
        /// </summary>
        /// <remarks>
        /// Useless in the vanilla game.
        /// </remarks>
        private Vector3 m_cameraPosition;

        /// <summary>
        /// The number of milliseconds in one game minute. Use this to control
        /// how fast the clock ticks.
        /// </summary>
        private int m_millisecondsPerGameMinute;

        /// <summary>
        /// The last timer tick value. Should be equal or close to the value of
        /// <see cref="TimeInMilliseconds"/>.
        /// </summary>
        /// <remarks>
        /// The game will act weird if this value is larger than 2147483648 (MAX_INT).
        /// </remarks>
        private uint m_lastClockTick;

        /// <summary>
        /// The hour value of the on-screen clock.
        /// </summary>
        private byte m_gameClockHours;

        /// <summary>
        /// The minute value of the on-screen clock.
        /// </summary>
        private byte m_gameClockMinutes;

        /// <summary>
        /// The current controller configuration.
        /// </summary>
        /// <remarks>
        /// I think this field is only meaningful on PS2.
        /// </remarks>
        private short m_currPadMode;

        /// <summary>
        /// The number of milliseconds passed since the start of the story mode.
        /// </summary>
        /// <remarks>
        /// The game will act weird if this value is larger than 2147483648 (MAX_INT).
        /// This value is sometimes referred to as the Global Timer.
        /// </remarks>
        private uint m_timeInMilliseconds;

        /// <summary>
        /// Animation speed scale factor.
        /// </summary>
        /// <remarks>
        /// This field is useless. Setting this field has no effect in the vanilla game
        /// as it always gets overridden when the game loads.
        /// </remarks>
        private float m_timeScale;

        /// <summary>
        /// Game timer scale factor.
        /// </summary>
        /// <remarks>
        /// This field is useless. Setting this field has no effect in the vanilla game
        /// as it always gets overridden when the game loads.
        /// </remarks>
        private float m_timeStep;

        /// <summary>
        /// Related to <see cref="TimeStep"/>.
        /// </summary>
        /// <remarks>
        /// This field is useless. Setting this field has no effect in the vanilla game
        /// as it always gets overridden when the game loads.
        /// </remarks>
        private float m_timeStepNonClipped;

        /// <summary>
        /// The number of frames rendered since the story mode began.
        /// </summary>
        private uint m_frameCounter;

        /// <summary>
        /// Useless value that is not used by the game.
        /// </summary>
        private float m_timeStep2;

        /// <summary>
        /// Useless value that is not used by the game.
        /// </summary>
        private float m_framesPerUpdate;

        /// <summary>
        /// Useless value that is not used by the game.
        /// </summary>
        private float m_timeScale2;

        /// <summary>
        /// The previous weather type in the weather cycle.
        /// </summary>
        /// <remarks>
        /// Changing this value doesn't actually affect the weather.
        /// Set <see cref="ForcedWeatherType"/> or <see cref="WeatherTypeInList"/>
        /// to change the weather.
        /// </remarks>
        private WeatherType m_oldWeatherType;

        /// <summary>
        /// The next weather type in the weather cycle.
        /// </summary>
        /// <remarks>
        /// Changing this value doesn't actually affect the weather.
        /// Set <see cref="ForcedWeatherType"/> or <see cref="WeatherTypeInList"/>
        /// to change the weather.
        /// </remarks>
        private WeatherType m_newWeatherType;

        /// <summary>
        /// Overrides the weather cycle and forces a specific weather type.
        /// </summary>
        private WeatherType m_forcedWeatherType;

        /// <summary>
        /// The current blend level between the previous and next weather type.
        /// </summary>
        /// <remarks>
        /// Changing this value doesn't actually affect the weather.
        /// Set <see cref="ForcedWeatherType"/> or <see cref="WeatherTypeInList"/>
        /// to change the weather.
        /// </remarks>
        [SaveDataPropertyName("WeatherInterpolation")]
        private float m_weatherInterpolationValue;

        /// <summary>
        /// The radio volume.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("MusicVolume")]
        private int m_prefsMusicVolume;

        /// <summary>
        /// The game environment volume.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("SfxVolume")]
        private int m_prefsSfxVolume;

        /// <summary>
        /// Enable or disable controller vibration.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("UseVibration")]
        private bool m_prefsUseVibration;

        /// <summary>
        /// Select stereo (false) or mono (true) audio output.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("UseMono")]
        private bool m_prefsStereoMono;

        /// <summary>
        /// Current radio station selection in the pause menu. Absolutely useless.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("RadioStation")]
        private RadioStation m_prefsRadioStation;

        /// <summary>
        /// The display brightness value.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("Brightness")]
        private int m_prefsBrightness;

        /// <summary>
        /// Enable or disable mission dialogue subtitles.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("ShowSubtitles")]
        private bool m_prefsShowSubtitles;

        /// <summary>
        /// Select the game language. The corresponding GXT file must be present in the
        /// game directory or the game will crash.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("Language")]
        private Language m_prefsLanguage;

        /// <summary>
        /// Enable or disable wide screen mode.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("UseWideScreen")]
        private bool m_prefsUseWideScreen;

        /// <summary>
        /// Enable or disable the 'trails' effect.
        /// </summary>
        /// <remarks>
        /// This setting is only present on PS2.
        /// </remarks>
        [SaveDataPropertyName("Trails")]
        private bool m_blurOn;

        /// <summary>
        /// Game executable compilation timestamp. Useless value and only set on PS2 saves.
        /// </summary>
        private Date m_compileDateAndTime;

        /// <summary>
        /// The current index in the weather cycle (0-63).
        /// </summary>
        /// <remarks>
        /// The game's weather cycle is hardcoded as 64 weather types. The next
        /// weather type in the sequence begins at the top of the hour.
        /// </remarks>
        private int m_weatherTypeInList;

        /// <summary>
        /// In-car camera position.
        /// </summary>
        [SaveDataPropertyName("CameraModeInCar")]
        private CameraMode m_cameraCarZoomIndicator;

        /// <summary>
        /// On-foot camera position.
        /// </summary>
        /// <remarks>
        /// Only the following values are valid:
        /// <see cref="CameraMode.Near"/>,
        /// <see cref="CameraMode.Middle"/>,
        /// <see cref="CameraMode.Far"/>
        /// </remarks>
        [SaveDataPropertyName("CameraModeOnFoot")]
        private CameraMode m_cameraPedZoomIndicator;

        /// <summary>
        /// Indicates whether this is an autosaved game.
        /// </summary>
        /// <remarks>
        /// Only present on the mobile version and Definitive Edition.
        /// </remarks>
        private QuickSaveState m_isQuickSave;

        /// <summary>
        /// Indicates whether cheats have been used on this game.
        /// </summary>
        /// <remarks>
        /// Only present on the Definitive Edition.
        /// </remarks>
        private bool m_cheatedFlag;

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
