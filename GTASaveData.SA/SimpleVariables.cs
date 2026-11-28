using GTASaveData.Interfaces;
using GTASaveData.Types;
using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.SA
{
    [SaveData]
    public partial class SimpleVariables : SaveDataObject
    {
        public const int MaxNameLength = 100;   // PC, not sure if different on other platforms

        internal const int SizeOfSimpleVariablesPC = 0x138;
        internal const int SizeOfSimpleVariablesPS2 = 0x148;
        internal const int SizeOfSimpleVariablesXbox = 0x150;
        internal const int SizeOfSimpleVariablesAndroid = 0x1A8;

        private uint m_versionId;
        private string m_lastMissionPassedName;
        private byte m_missionPackGame;
        private LevelType m_currLevel;
        private Vector3 m_cameraPosition;
        private int m_millisecondsPerGameMinute;
        private uint m_lastClockTick;
        private byte m_gameClockMonths;
        private byte m_gameClockDays;
        private byte m_gameClockHours;
        private byte m_gameClockMinutes;
        private byte m_gameClockDayOfWeek;
        private byte m_storedGameClockMonths;
        private byte m_storedGameClockDays;
        private byte m_storedGameClockHours;
        private byte m_storedGameClockMinutes;
        private bool m_clockHasBeenStored;
        private short m_currPadMode;
        private bool m_hasPlayerCheated;
        private uint m_timeInMilliseconds;
        private float m_TimeScale;
        private float m_TimeStep;
        private float m_TimeStepNonClipped;
        private uint m_frameCounter;
        private WeatherType m_oldWeatherType;
        private WeatherType m_newWeatherType;
        private WeatherType m_forcedWeatherType;

        [SaveDataPropertyName("WeatherInterpolation")]
        private float m_weatherInterpolationValue;

        private int m_weatherTypeInList;
        private float m_rain;
        private int m_cameraCarZoomIndicator;
        private int m_cameraPedZoomIndicator;
        private int m_currArea;
        private bool m_invertLook4Pad;
        private int m_extraColour;
        private bool m_extraColourOn;

        [SaveDataPropertyName("ExtraColourInterpolation")]
        private float m_extraColourInter;

        private WeatherType m_extraColourWeatherType;
        private int m_waterConfiguration;

        [SaveDataPropertyName("LARiots")]
        private bool m_laRiots;

        [SaveDataPropertyName("LARiotsNoPoliceCars")]
        private bool m_laRiotsNoPoliceCars;

        private int m_maximumWantedLevel;
        private int m_maximumChaosLevel;
        private bool m_germanGame;
        private bool m_frenchGame;
        private bool m_nastyGame;

        [SaveDataPropertyName("CinematicCamMessagesLeftToDisplay")]
        private byte m_cineyCamMessageDisplayed;

        private SystemTime m_timeLastSaved;
        private int m_targetMarkerHandle;
        private bool m_HasDisplayedPlayerQuitEnterCarHelpText;
        private bool m_allTaxisHaveNitro;
        private bool m_prostiutesPayYou;

        public SimpleVariables()
        {
            m_lastMissionPassedName = "";
            m_timeLastSaved = new SystemTime();
            m_cameraPosition = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            SASaveParams p = (SASaveParams) prm;

            m_versionId = buf.ReadUInt32();
            m_lastMissionPassedName = buf.ReadChars(MaxNameLength);
            m_missionPackGame = buf.ReadByte();
            buf.Align4();
            m_currLevel = (LevelType) buf.ReadInt32();
            m_cameraPosition = buf.ReadStruct<Vector3>();
            m_millisecondsPerGameMinute = buf.ReadInt32();
            m_lastClockTick = buf.ReadUInt32();
            m_gameClockMonths = buf.ReadByte();
            m_gameClockDays = buf.ReadByte();
            m_gameClockHours = buf.ReadByte();
            m_gameClockMinutes = buf.ReadByte();
            m_gameClockDayOfWeek = buf.ReadByte();
            m_storedGameClockMonths = buf.ReadByte();
            m_storedGameClockDays = buf.ReadByte();
            m_storedGameClockHours = buf.ReadByte();
            m_storedGameClockMinutes = buf.ReadByte();
            m_clockHasBeenStored = buf.ReadBool();
            m_currPadMode = buf.ReadInt16();
            m_hasPlayerCheated = buf.ReadBool();
            buf.Align4();
            m_timeInMilliseconds = buf.ReadUInt32();
            m_TimeScale = buf.ReadFloat();
            m_TimeStep = buf.ReadFloat();
            m_TimeStepNonClipped = buf.ReadFloat();
            m_frameCounter = buf.ReadUInt32();
            m_oldWeatherType = (WeatherType) buf.ReadInt16();
            m_newWeatherType = (WeatherType) buf.ReadInt16();
            m_forcedWeatherType = (WeatherType) buf.ReadInt16();
            buf.Align4();
            m_weatherInterpolationValue = buf.ReadFloat();
            m_weatherTypeInList = buf.ReadInt32();
            m_rain = buf.ReadFloat();
            m_cameraCarZoomIndicator = buf.ReadInt32();
            m_cameraPedZoomIndicator = buf.ReadInt32();
            m_currArea = buf.ReadInt32();
            m_invertLook4Pad = buf.ReadBool();
            buf.Align4();
            m_extraColour = buf.ReadInt32();
            m_extraColourOn = buf.ReadBool();
            buf.Align4();
            m_extraColourInter = buf.ReadFloat();
            m_extraColourWeatherType = (WeatherType) buf.ReadInt32();
            m_waterConfiguration = buf.ReadInt32();
            m_laRiots = buf.ReadBool();
            m_laRiotsNoPoliceCars = buf.ReadBool();
            buf.Align4();
            m_maximumWantedLevel = buf.ReadInt32();
            m_maximumChaosLevel = buf.ReadInt32();
            m_germanGame = buf.ReadBool();
            m_frenchGame = buf.ReadBool();
            m_nastyGame = buf.ReadBool();
            buf.Align4();
            buf.Skip(0x2C);
            m_cineyCamMessageDisplayed = buf.ReadByte();
            buf.Skip(1);    // Android: BlurOn
            m_timeLastSaved = buf.ReadStruct<SystemTime>();
            buf.Align4();
            m_targetMarkerHandle = buf.ReadInt32();
            m_HasDisplayedPlayerQuitEnterCarHelpText = buf.ReadBool();
            m_allTaxisHaveNitro = buf.ReadBool();
            m_prostiutesPayYou = buf.ReadBool();
            buf.Align4();

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SASaveParams p = (SASaveParams) prm;

            buf.Write(m_versionId);
            buf.Write(m_lastMissionPassedName, MaxNameLength);
            buf.Write(m_missionPackGame);
            buf.Align4();
            buf.Write((int) m_currLevel);
            buf.Write(m_cameraPosition);
            buf.Write(m_millisecondsPerGameMinute);
            buf.Write(m_lastClockTick);
            buf.Write(m_gameClockMonths);
            buf.Write(m_gameClockDays);
            buf.Write(m_gameClockHours);
            buf.Write(m_gameClockMinutes);
            buf.Write(m_gameClockDayOfWeek);
            buf.Write(m_storedGameClockMonths);
            buf.Write(m_storedGameClockDays);
            buf.Write(m_storedGameClockHours);
            buf.Write(m_storedGameClockMinutes);
            buf.Write(m_clockHasBeenStored);
            buf.Write(m_currPadMode);
            buf.Write(m_hasPlayerCheated);
            buf.Align4();
            buf.Write(m_timeInMilliseconds);
            buf.Write(m_TimeScale);
            buf.Write(m_TimeStep);
            buf.Write(m_TimeStepNonClipped);
            buf.Write(m_frameCounter);
            buf.Write((short) m_oldWeatherType);
            buf.Write((short) m_newWeatherType);
            buf.Write((short) m_forcedWeatherType);
            buf.Align4();
            buf.Write(m_weatherInterpolationValue);
            buf.Write(m_weatherTypeInList);
            buf.Write(m_rain);
            buf.Write(m_cameraCarZoomIndicator);
            buf.Write(m_cameraPedZoomIndicator);
            buf.Write(m_currArea);
            buf.Write(m_invertLook4Pad);
            buf.Align4();
            buf.Write(m_extraColour);
            buf.Write(m_extraColourOn);
            buf.Align4();
            buf.Write(m_extraColourInter);
            buf.Write((int) m_extraColourWeatherType);
            buf.Write(m_waterConfiguration);
            buf.Write(m_laRiots);
            buf.Write(m_laRiotsNoPoliceCars);
            buf.Align4();
            buf.Write(m_maximumWantedLevel);
            buf.Write(m_maximumChaosLevel);
            buf.Write(m_germanGame);
            buf.Write(m_frenchGame);
            buf.Write(m_nastyGame);
            buf.Align4();
            buf.Skip(0x2C);
            buf.Write(m_cineyCamMessageDisplayed);
            buf.Skip(1);  // Android: BlurOn
            buf.Write(m_timeLastSaved);
            buf.Align4();
            buf.Write(m_targetMarkerHandle);
            buf.Write(m_HasDisplayedPlayerQuitEnterCarHelpText);
            buf.Write(m_allTaxisHaveNitro);
            buf.Write(m_prostiutesPayYou);
            buf.Align4();

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override int GetSize(SerializationParams prm)
        {
            SASaveParams p = (SASaveParams) prm;

            if (p.IsPC)
            {
                return SizeOfSimpleVariablesPC;
            }

            throw new NotSupportedException();
        }
    }

    public enum WeatherType
    {
        None = -1,
        ExtraSunnyLA,
        SunnyLA,
        ExtraSunnySmogLA,
        SunnySmogLA,
        CloudyLA,
        SunnySF,
        ExtraSunnySF,
        CloudySF,
        RainySF,
        FoggySF,
        SunnyVegas,
        ExtraSunnyVegas,
        CloudyVegas,
        ExtraSunnyCountryside,
        SunnyCountryside,
        CloudyCountryside,
        RainyCountryside,
        ExtraSunnyDesert,
        SunnyDesert,
        SandstormDesert,
        Underwater,
        ExtraColours1,
        ExtraColours2
    }

    // TODO: confirm
    public enum LevelType
    {
        Countryside,
        LA,
        SF,
        Vegas,
        Desert
    }
}
