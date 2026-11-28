using GTASaveData.Interfaces;
using GTASaveData.Types;
using System;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class SimpleVariables : SaveDataObject
    {
        public const int MaxMissionPassedNameLength = 24;
        public const int MaxMissionPassedNameLengthMobile = 28;
        public const int RadioStationListCount = 10;
        public const int SteamMagic = 0x3DF5C2FD;

        private int m_saveVersionNumber;
        private string m_lastMissionPassedName;
        private SystemTime m_timeStamp;
        private int m_sizeOfGameInBytes;
        private Level m_currLevel;
        private Vector3 m_cameraPosition;
        private int m_steamMagicNumber;
        private int m_millisecondsPerGameMinute;
        private uint m_lastClockTick;
        private byte m_gameClockHours;
        private byte m_gameClockMinutes;
        private short m_currPadMode;
        private uint m_timeInMilliseconds;
        private float m_timerTimeScale;
        private float m_timerTimeStep;
        private float m_timerTimeStepNonClipped;
        private uint m_frameCounter;
        private float m_timeStep;
        private float m_framesPerUpdate;
        private float m_timeScale;
        private WeatherType m_oldWeatherType;
        private WeatherType m_newWeatherType;
        private WeatherType m_forcedWeatherType;

        [SaveDataPropertyName("WeatherInterpolation")]
        private float m_weatherInterpolationValue;

        private int m_weatherTypeInList;
        private float m_cameraCarZoomIndicator;
        private float m_cameraPedZoomIndicator;
        private Interior m_currArea;
        private bool m_allTaxisHaveNitro;
        private bool m_invertLook4Pad;
        private int m_extraColour;
        private bool m_extraColourOn;

        [SaveDataPropertyName("ExtraColourInterpolation")]
        private float m_extraColourInter;

        private ObservableArray<int> m_radioStationPositionList;

        public SimpleVariables()
        {
            m_lastMissionPassedName = "";
            m_timeStamp = SystemTime.MinValue;
            m_radioStationPositionList = new ObservableArray<int>();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            if (p.IsMobile)
            {
                m_saveVersionNumber = buf.ReadInt32();
                m_lastMissionPassedName = buf.ReadChars(MaxMissionPassedNameLengthMobile, unicode: true);
            }
            else
            {
                m_lastMissionPassedName = buf.ReadChars(MaxMissionPassedNameLength, unicode: true);
                m_timeStamp = buf.ReadStruct<SystemTime>();
            }
            m_sizeOfGameInBytes = buf.ReadInt32();
            m_currLevel = (Level) buf.ReadInt32();
            m_cameraPosition = buf.ReadStruct<Vector3>();
            if (p.IsPC && p.IsSteam) m_steamMagicNumber = buf.ReadInt32();
            m_millisecondsPerGameMinute = buf.ReadInt32();
            m_lastClockTick = buf.ReadUInt32();
            m_gameClockHours = (byte) buf.ReadInt32();
            buf.Align4();
            m_gameClockMinutes = (byte) buf.ReadInt32();
            buf.Align4();
            m_currPadMode = buf.ReadInt16();
            buf.Align4();
            m_timeInMilliseconds = buf.ReadUInt32();
            m_timerTimeScale = buf.ReadFloat();
            m_timerTimeStep = buf.ReadFloat();
            m_timerTimeStepNonClipped = buf.ReadFloat();
            m_frameCounter = buf.ReadUInt32();
            m_timeStep = buf.ReadFloat();
            m_framesPerUpdate = buf.ReadFloat();
            m_timeScale = buf.ReadFloat();
            m_oldWeatherType = (WeatherType) buf.ReadInt16();
            buf.Align4();
            m_newWeatherType = (WeatherType) buf.ReadInt16();
            buf.Align4();
            m_forcedWeatherType = (WeatherType) buf.ReadInt16();
            buf.Align4();
            m_weatherInterpolationValue = buf.ReadFloat();
            m_weatherTypeInList = buf.ReadInt32();
            m_cameraCarZoomIndicator = buf.ReadFloat();
            m_cameraPedZoomIndicator = buf.ReadFloat();
            m_currArea = (Interior) buf.ReadInt32();
            m_allTaxisHaveNitro = buf.ReadBool();
            buf.Align4();
            m_invertLook4Pad = buf.ReadBool();
            buf.Align4();
            m_extraColour = buf.ReadInt32();
            m_extraColourOn = buf.ReadBool(4);
            m_extraColourInter = buf.ReadFloat();
            m_radioStationPositionList = buf.ReadArray<int>(RadioStationListCount);

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            if (p.IsMobile)
            {
                buf.Write(m_saveVersionNumber);
                buf.Write(m_lastMissionPassedName, MaxMissionPassedNameLengthMobile, unicode: true);
            }
            else
            {
                buf.Write(m_lastMissionPassedName, MaxMissionPassedNameLength, unicode: true);
                buf.Write(m_timeStamp);
            }
            buf.Write(m_sizeOfGameInBytes);
            buf.Write((int) m_currLevel);
            buf.Write(m_cameraPosition);
            if (p.IsPC && p.IsSteam) buf.Write(m_steamMagicNumber);
            buf.Write(m_millisecondsPerGameMinute);
            buf.Write(m_lastClockTick);
            buf.Write(m_gameClockHours);
            buf.Align4();
            buf.Write(m_gameClockMinutes);
            buf.Align4();
            buf.Write(m_currPadMode);
            buf.Align4();
            buf.Write(m_timeInMilliseconds);
            buf.Write(m_timerTimeScale);
            buf.Write(m_timerTimeStep);
            buf.Write(m_timerTimeStepNonClipped);
            buf.Write(m_frameCounter);
            buf.Write(m_timeStep);
            buf.Write(m_framesPerUpdate);
            buf.Write(m_timeScale);
            buf.Write((short) m_oldWeatherType);
            buf.Align4();
            buf.Write((short) m_newWeatherType);
            buf.Align4();
            buf.Write((short) m_forcedWeatherType);
            buf.Align4();
            buf.Write(m_weatherInterpolationValue);
            buf.Write(m_weatherTypeInList);
            buf.Write(m_cameraCarZoomIndicator);
            buf.Write(m_cameraPedZoomIndicator);
            buf.Write((int) m_currArea);
            buf.Write(m_allTaxisHaveNitro);
            buf.Align4();
            buf.Write(m_invertLook4Pad);
            buf.Align4();
            buf.Write(m_extraColour);
            buf.Write(m_extraColourOn, 4);
            buf.Write(m_extraColourInter);
            buf.Write(m_radioStationPositionList, RadioStationListCount);

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override int GetSize(SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            if (p.IsMobile)
            {
                return 0xE0;
            }
            else if (p.IsPC)
            {
                if (p.IsSteam)
                {
                    return 0xE8;
                }
                return 0xE4;
            }

            throw SizeNotDefined(p);
        }
    }

    public enum Interior
    {
        None,
        Hotel,
        Mansion,
        Bank,
        Mall,
        StripClub,
        Lawyers,
        CoffeeShop,
        ConcertHall,
        Studio,
        RifleRange,
        BikerBar,
        PoliceStation,
        Everywhere,
        Dirt,
        Blood,
        OvalRing,
        MalibuClub,
        PrintWorks
    }

    public enum Level
    {
        None,
        Beach,
        Mainland,
    }

    public enum Language
    {
        English,
        French,
        German,
        Italian,
        Spanish,
        Japanese,
    }

    public enum WeatherType
    {
        None = -1,
        Sunny,
        Cloudy,
        Rainy,
        Foggy,
        ExtraSunny,
        Hurricane,
        ExtraColours
    }
}
