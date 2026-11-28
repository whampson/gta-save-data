using GTASaveData.Interfaces;
using GTASaveData.Types;
using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.VCS
{
    [SaveData]
    public partial class SimpleVariables : SaveDataObject
    {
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
        private bool m_isExtraColorOn;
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
        private Vector3 m_playerPosition;
        private bool m_trailsOn;
        private Date m_timeStamp;

        private int m_unknown78hPS2;
        private int m_unknown7ChPS2;
        private int m_unknown90hPS2;
        private int m_unknownB8hPSP;
        private byte m_unknownD8hPS2;
        private byte m_unknownD9hPS2;

        public SimpleVariables()
        {
            m_timeStamp = Date.MinValue;
            m_targetPosition = new Vector2();
            m_playerPosition = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            VCSSaveParams param = p as VCSSaveParams;

            buf.Skip(8); // unused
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
            m_isExtraColorOn = buf.ReadBool(4);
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
                m_prefsMusicVolume = buf.ReadInt32();
                m_prefsSfxVolume = buf.ReadInt32();
                m_prefsRadioStation = (RadioStation) buf.ReadByte();
                m_prefsStereoMono = buf.ReadBool();
                buf.Skip(2);
                m_unknown90hPS2 = buf.ReadInt32();
                buf.Skip(9 * 4);    // unused
                m_padMode = buf.ReadInt16();
                buf.Skip(2);
                m_prefsInvertLook = !buf.ReadBool(4);  // negated
                m_prefsUseVibration = buf.ReadBool();
                buf.Skip(3);
                m_hasPlayerCheated = buf.ReadBool(4);
                m_allTaxisHaveNitro = buf.ReadBool(4);
                m_targetIsOn = buf.ReadBool();
                buf.Skip(3);
                m_targetPosition = buf.ReadStruct<Vector2>();
                m_unknownD8hPS2 = buf.ReadByte();
                m_unknownD9hPS2 = buf.ReadByte();
                buf.Skip(2);
                m_playerPosition = buf.ReadStruct<Vector3>();
                m_trailsOn = buf.ReadBool(4);
                m_timeStamp = buf.ReadStruct<Date>();
            }
            else if (param.IsPSP)
            {
                m_blurOn = buf.ReadBool();
                buf.Skip(3);
                m_prefsMusicVolume = buf.ReadInt32();
                m_prefsSfxVolume = buf.ReadInt32();
                m_prefsRadioStation = (RadioStation) buf.ReadByte();
                m_prefsStereoMono = buf.ReadBool();
                buf.Skip(2);
                buf.Skip(9 * 4);    // unused
                m_padMode = buf.ReadInt16();
                m_prefsInvertLook = !buf.ReadBool();  // negated
                m_swapNippleAndDPad = buf.ReadBool();
                m_hasPlayerCheated = buf.ReadBool();
                m_allTaxisHaveNitro = buf.ReadBool();
                m_targetIsOn = buf.ReadBool();
                buf.Skip(1);
                m_targetPosition = buf.ReadStruct<Vector2>();
                m_unknownB8hPSP = buf.ReadInt32();
                m_playerPosition = buf.ReadStruct<Vector3>();
            }

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            VCSSaveParams param = p as VCSSaveParams;

            buf.Skip(4);    // unused
            buf.Write(3);   // always 3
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
            buf.Write(m_isExtraColorOn, 4);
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
                buf.Write(m_prefsMusicVolume);
                buf.Write(m_prefsSfxVolume);
                buf.Write((byte) m_prefsRadioStation);
                buf.Write(m_prefsStereoMono);
                buf.Skip(2);
                buf.Write(m_unknown90hPS2);
                buf.Skip(9 * 4);            // unused
                buf.Write(m_padMode);
                buf.Skip(2);
                buf.Write(!m_prefsInvertLook, 4);  // negated
                buf.Write(m_prefsUseVibration);
                buf.Skip(3);
                buf.Write(m_hasPlayerCheated, 4);
                buf.Write(m_allTaxisHaveNitro, 4);
                buf.Write(m_targetIsOn);
                buf.Skip(3);
                buf.Write(m_targetPosition);
                buf.Write(m_unknownD8hPS2);
                buf.Write(m_unknownD9hPS2);
                buf.Skip(2);
                buf.Write(m_playerPosition);
                buf.Write(m_trailsOn, 4);
                buf.Write(m_timeStamp);
            }
            else if (param.IsPSP)
            {
                buf.Write(m_blurOn);
                buf.Skip(3);
                buf.Write(m_prefsMusicVolume);
                buf.Write(m_prefsSfxVolume);
                buf.Write((byte) m_prefsRadioStation);
                buf.Write(m_prefsStereoMono);
                buf.Skip(2);
                buf.Skip(9 * 4);    // unused
                buf.Write(m_padMode);
                buf.Write(!m_prefsInvertLook); // negated
                buf.Write(m_swapNippleAndDPad);
                buf.Write(m_hasPlayerCheated);
                buf.Write(m_allTaxisHaveNitro);
                buf.Write(m_targetIsOn);
                buf.Skip(1);
                buf.Write(m_targetPosition);
                buf.Write(m_unknownB8hPSP);
                buf.Write(m_playerPosition);
            }

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            VCSSaveParams param = p as VCSSaveParams;

            if (param.IsPSP) return 0xC8;
            if (param.IsPS2) return 0x104;
            throw SizeNotDefined(param);
        }
    }

    public enum WeatherType
    {
        Sunny,
        Cloudy,
        Rainy,
        Foggy,
        ExtraSunny,
        Hurricane,
        ExtraColours,
        ExtraSunny2
    }

    public enum RadarMode
    {
        MapAndBlips,
        BlipsOnly,
        RadarOff,
    }

    public enum RadioStation
    {
        // TODO: confirm these
        FlashFM,
        VRock,
        Paradise,
        VCPR,
        VCFL,
        Wave103,
        Fresh105,
        Espantoso,
        Emotion,
        None
    }
}
