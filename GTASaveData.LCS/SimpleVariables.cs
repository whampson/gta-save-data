using GTASaveData.Interfaces;
using GTASaveData.Types;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class SimpleVariables : SaveDataObject
    {
        public const int MaxMissionPassedNameLength = 60;

        private string m_lastMissionPassedName;
        private int m_currentLevel;
        private int m_currentArea;

        [SaveDataPropertyName("Language")]
        private int m_prefsLanguage;

        private int m_millisecondsPerGameMinute;
        private uint m_lastClockTick;
        private byte m_gameClockHours;
        private byte m_gameClockMinutes;
        private short m_gameClockSeconds;
        private uint m_timeInMilliseconds;
        private float m_timeScale;
        private float m_timeStep;
        private float m_timeStepNonClipped;
        private float m_framesPerUpdate;
        private uint m_frameCounter;
        private WeatherType m_oldWeatherType;
        private WeatherType m_newWeatherType;
        private WeatherType m_forcedWeatherType;
        private int m_weatherTypeInList;
        private float m_weatherInterpolationValue;
        private Vector3 m_cameraPosition;
        private float m_cameraModeInCar;
        private float m_cameraModeOnFoot;
        private int m_extraColor;
        private bool m_extraColorIsOn;
        private float m_extraColorInterpolation;

        [SaveDataPropertyName("Brightness")]
        private int m_prefsBrightness;

        [SaveDataPropertyName("DisplayHud")]
        private bool m_prefsDisplayHud;

        [SaveDataPropertyName("ShowSubtitles")]
        private bool m_prefsShowSubtitles;

        [SaveDataPropertyName("RadarMode")]
        private RadarMode m_prefsRadarMode;

        private bool m_blurOn;  // PSP color filter

        [SaveDataPropertyName("UseWideScreen")]
        private bool m_prefsUseWideScreen;

        [SaveDataPropertyName("MusicVolume")]
        private int m_prefsMusicVolume;

        [SaveDataPropertyName("SfxVolume")]
        private int m_prefsSfxVolume;

        [SaveDataPropertyName("RadioStation")]
        private RadioStation m_prefsRadioStation;

        [SaveDataPropertyName("StereoOutput")]
        private bool m_prefsStereoMono;

        private short m_padMode;

        [SaveDataPropertyName("InvertLook")]
        private bool m_prefsInvertLook;

        [SaveDataPropertyName("UseVibration")]
        private bool m_prefsUseVibration;

        private bool m_swapNippleAndDPad;
        private bool m_hasPlayerCheated;
        private bool m_allTaxisHaveNitro;
        private bool m_targetIsOn;
        private Vector2 m_targetPosition;
        private Date m_timeStamp;
        private int m_unknown78hPS2;
        private int m_unknown7ChPS2;
        private int m_unknown90hPS2;

        public SimpleVariables()
        {
            m_lastMissionPassedName = "";
            m_timeStamp = Date.MinValue;
            m_cameraPosition = new Vector3();
            m_targetPosition = new Vector2();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            buf.Skip(8); // unused
            if (param.IsMobile)
            {
                buf.Skip(4); // unused
                m_lastMissionPassedName = buf.ReadChars(MaxMissionPassedNameLength, unicode: true);
            }
            m_currentLevel = buf.ReadInt32();
            m_currentArea = buf.ReadInt32();
            m_prefsLanguage = buf.ReadInt32();
            m_millisecondsPerGameMinute = buf.ReadInt32();
            m_lastClockTick = buf.ReadUInt32();
            m_gameClockHours = buf.ReadByte();
            m_gameClockMinutes = buf.ReadByte();
            m_gameClockSeconds = buf.ReadInt16();
            m_timeInMilliseconds = buf.ReadUInt32();
            m_timeScale = buf.ReadFloat();
            m_timeStep = buf.ReadFloat();
            m_timeStepNonClipped = buf.ReadFloat();
            m_framesPerUpdate = buf.ReadFloat();
            m_frameCounter = buf.ReadUInt32();
            m_oldWeatherType = (WeatherType) buf.ReadInt16();
            m_newWeatherType = (WeatherType) buf.ReadInt16();
            m_forcedWeatherType = (WeatherType) buf.ReadInt16();
            buf.Skip(2);
            m_weatherTypeInList = buf.ReadInt32();
            m_weatherInterpolationValue = buf.ReadFloat();
            m_cameraPosition = buf.ReadStruct<Vector3>();
            m_cameraModeInCar = buf.ReadFloat();
            m_cameraModeOnFoot = buf.ReadFloat();
            m_extraColor = buf.ReadInt32();       // for interiors, I think
            m_extraColorIsOn = buf.ReadBool(4);
            m_extraColorInterpolation = buf.ReadFloat();
            m_prefsBrightness = buf.ReadInt32();
            m_prefsDisplayHud = buf.ReadBool();
            m_prefsShowSubtitles = buf.ReadBool();
            buf.Skip(2);
            m_prefsRadarMode = (RadarMode) buf.ReadInt32();
            if (param.IsPS2)
            {
                m_blurOn = buf.ReadBool(4);
                m_unknown78hPS2 = buf.ReadInt32();    // possibly unused setting
                m_unknown7ChPS2 = buf.ReadInt32();    // possibly unused setting
                m_prefsUseWideScreen = buf.ReadBool(4);
            }
            else
            {
                m_blurOn = buf.ReadBool();
                buf.Skip(3);
            }
            m_prefsMusicVolume = buf.ReadInt32();
            m_prefsSfxVolume = buf.ReadInt32();
            m_prefsRadioStation = (RadioStation) buf.ReadByte();
            m_prefsStereoMono = buf.ReadBool();
            buf.Skip(2);
            if (param.IsPS2)
            {
                m_unknown90hPS2 = buf.ReadInt32();
                buf.Skip(9 * 4);    // unused
            }
            else
            {
                buf.Skip(10 * 4); // unused
            }
            if (!param.IsPSP) buf.Skip(4); // unused
            m_padMode = buf.ReadInt16();
            if (param.IsPS2)
            {
                buf.Skip(2);
                m_prefsInvertLook = !buf.ReadBool(4);  // negated
                m_prefsUseVibration = buf.ReadBool();
                buf.Skip(3);
                m_hasPlayerCheated = buf.ReadBool(4);
                m_allTaxisHaveNitro = buf.ReadBool(4);
                m_targetIsOn = buf.ReadBool();
                buf.Skip(3);
            }
            else
            {
                m_prefsInvertLook = buf.ReadBool();
                if (param.IsPSP) m_prefsInvertLook = !m_prefsInvertLook;
                m_swapNippleAndDPad = buf.ReadBool();
                m_hasPlayerCheated = buf.ReadBool();
                m_allTaxisHaveNitro = buf.ReadBool();
                m_targetIsOn = buf.ReadBool();
                buf.Skip(1);
            }
            m_targetPosition = buf.ReadStruct<Vector2>();
            if (param.IsPS2)
            {
                buf.Skip(4);    // unused
                m_timeStamp = buf.ReadStruct<Date>();
            }

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            buf.Skip(4); // unused
            if (param.IsPS2 || param.IsPSP) buf.Write(3);
            else buf.Write(8);
            if (param.IsMobile)
            {
                buf.Skip(4); // unused
                buf.Write(m_lastMissionPassedName, MaxMissionPassedNameLength, unicode: true);
            }
            buf.Write(m_currentLevel);
            buf.Write(m_currentArea);
            buf.Write(m_prefsLanguage);
            buf.Write(m_millisecondsPerGameMinute);
            buf.Write(m_lastClockTick);
            buf.Write(m_gameClockHours);
            buf.Write(m_gameClockMinutes);
            buf.Write(m_gameClockSeconds);
            buf.Write(m_timeInMilliseconds);
            buf.Write(m_timeScale);
            buf.Write(m_timeStep);
            buf.Write(m_timeStepNonClipped);
            buf.Write(m_framesPerUpdate);
            buf.Write(m_frameCounter);
            buf.Write((short) m_oldWeatherType);
            buf.Write((short) m_newWeatherType);
            buf.Write((short) m_forcedWeatherType);
            buf.Skip(2);
            buf.Write(m_weatherTypeInList);
            buf.Write(m_weatherInterpolationValue);
            buf.Write(m_cameraPosition);
            buf.Write(m_cameraModeInCar);
            buf.Write(m_cameraModeOnFoot);
            buf.Write(m_extraColor);
            buf.Write(m_extraColorIsOn, 4);
            buf.Write(m_extraColorInterpolation);
            buf.Write(m_prefsBrightness);
            buf.Write(m_prefsDisplayHud);
            buf.Write(m_prefsShowSubtitles);
            buf.Skip(2);
            buf.Write((int) m_prefsRadarMode);
            if (param.IsPS2)
            {
                buf.Write(m_blurOn, 4);
                buf.Write(m_unknown78hPS2);
                buf.Write(m_unknown7ChPS2);
                buf.Write(m_prefsUseWideScreen, 4);
            }
            else
            {
                buf.Write(m_blurOn);
                buf.Skip(3);
            }
            buf.Write(m_prefsMusicVolume);
            buf.Write(m_prefsSfxVolume);
            buf.Write((byte) m_prefsRadioStation);
            buf.Write(m_prefsStereoMono);
            buf.Skip(2);
            if (param.IsPS2)
            {
                buf.Write(m_unknown90hPS2);
                buf.Skip(9 * 4);    // unused
            }
            else
            {
                buf.Skip(10 * 4); // unused
            }
            if (!param.IsPSP) buf.Skip(4); // unused
            buf.Write(m_padMode);
            if (param.IsPS2)
            {
                buf.Skip(2);
                buf.Write(!m_prefsInvertLook, 4);  // negated
                buf.Write(m_prefsUseVibration);
                buf.Skip(3);
                buf.Write(m_hasPlayerCheated, 4);
                buf.Write(m_allTaxisHaveNitro, 4);
                buf.Write(m_targetIsOn);
                buf.Skip(3);
            }
            else
            {
                bool invertLook = m_prefsInvertLook;
                if (param.IsPSP) invertLook = !invertLook;
                buf.Write(invertLook);
                buf.Write(m_swapNippleAndDPad);
                buf.Write(m_hasPlayerCheated);
                buf.Write(m_allTaxisHaveNitro);
                buf.Write(m_targetIsOn);
                buf.Skip(1);
            }
            buf.Write(m_targetPosition);
            if (param.IsPS2)
            {
                buf.Skip(4);    // unused
                buf.Write(m_timeStamp);
            }

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsPSP) return 0xBC;
            if (param.IsPS2) return 0xF8;
            if (param.IsMobile) return 0x13C;
            throw SizeNotDefined(param);
        }
    }

    public enum WeatherType
    {
        [Description("(none)")]
        None = -1,

        [Description("Sunny")]
        Sunny,

        [Description("Cloudy")]
        Cloudy,

        [Description("Rainy")]
        Rainy,

        [Description("Foggy")]
        Foggy,

        [Description("Extra Sunny")]
        ExtraSunny,

        [Description("Hurricane")]
        Hurricane,

        [Description("EXTRACOLOURS")]
        ExtraColours,

        [Description("Snow")]
        Snow       // PSP only :(
    }

    public enum RadarMode
    {
        [Description("Map & Blips")]
        MapAndBlips,

        [Description("Blips Only")]
        BlipsOnly,

        [Description("Radar Off")]
        RadarOff,
    }
}
