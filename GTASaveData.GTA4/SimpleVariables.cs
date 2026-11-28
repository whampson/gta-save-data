using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA4
{

    // TODO: Copied from VC; verify/update for GTA IV
    public enum WeatherType
    {
        None = -1,
        Sunny,
        Cloudy,
        Rainy,
        Foggy,
        ExtraSunny,
        Hurricane,
        ExtraColors
    }

    [SaveData]
    public partial class SimpleVariables : Block
    {
        private int m_closestSafehouseIndex;
        private bool m_fadeInAfterLoad;
        private int m_unknown04h;
        private int m_unknown08h;
        private Vector3 m_cameraPosition;
        private int m_unknown1Ch;
        private int m_millisecondsPerGameMinute;
        private uint m_lastClockTick;
        private int m_gameClockMonths;
        private int m_gameClockDays;
        private int m_gameClockHours;
        private int m_gameClockMinutes;
        private int m_gameClockDayOfWeek;
        private bool m_hasPlayerCheated;
        private uint m_timeInMilliseconds;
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
        private int m_cameraGunZoomIndicator;
        private int m_unknown6Ch;
        private int m_unknown70h;
        private int m_unknown74h;
        private int m_unknown78h;
        private int m_unknown7Ch;
        private int m_maximumWantedLevel;
        private int m_maximumChaos;
        private int m_unknown88h;
        private int m_unknown8Ch;
        private byte m_unknown90h;
        private int m_targetMarkerHandle;
        private byte m_unknown98h;
        private int m_unknown9Ch;
        private int m_unknownA0h;
        private int m_unknownA4h;
        private int m_unknownA8h;
        private int m_unknownACh;

        public SimpleVariables()
        {
            m_cameraPosition = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            BlockHeader head = ReadBlockHeader(buf);
            buf.Mark();

            m_closestSafehouseIndex = buf.ReadInt32();
            m_fadeInAfterLoad = buf.ReadBool();
            _ = buf.Skip(3);
            m_unknown04h = buf.ReadInt32();
            m_unknown08h = buf.ReadInt32();
            m_cameraPosition = buf.ReadStruct<Vector3>();
            m_unknown1Ch = buf.ReadInt32();
            m_millisecondsPerGameMinute = buf.ReadInt32();
            m_lastClockTick = buf.ReadUInt32();
            m_gameClockMonths = buf.ReadInt32();
            m_gameClockDays = buf.ReadInt32();
            m_gameClockHours = buf.ReadInt32();
            m_gameClockMinutes = buf.ReadInt32();
            m_gameClockDayOfWeek = buf.ReadInt32();
            m_hasPlayerCheated = buf.ReadBool();
            _ = buf.Skip(3);
            m_timeInMilliseconds = buf.ReadUInt32();
            m_frameCounter = buf.ReadUInt32();
            m_oldWeatherType = (WeatherType) buf.ReadInt32();
            m_newWeatherType = (WeatherType) buf.ReadInt32();
            m_forcedWeatherType = (WeatherType) buf.ReadInt32();
            m_weatherInterpolationValue = buf.ReadFloat();
            m_weatherTypeInList = buf.ReadInt32();
            m_rain = buf.ReadFloat();
            m_cameraCarZoomIndicator = buf.ReadInt32();
            m_cameraPedZoomIndicator = buf.ReadInt32();
            m_cameraGunZoomIndicator = buf.ReadInt32();
            m_unknown6Ch = buf.ReadInt32();
            m_unknown70h = buf.ReadInt32();
            m_unknown74h = buf.ReadInt32();
            m_unknown78h = buf.ReadInt32();
            m_unknown7Ch = buf.ReadInt32();
            m_maximumWantedLevel = buf.ReadInt32();
            m_maximumChaos = buf.ReadInt32();
            m_unknown88h = buf.ReadInt32();
            m_unknown8Ch = buf.ReadInt32();
            m_unknown90h = buf.ReadByte();
            buf.Skip(3);
            m_targetMarkerHandle = buf.ReadInt32();
            m_unknown98h = buf.ReadByte();
            buf.Skip(3);
            m_unknown9Ch = buf.ReadInt32();
            m_unknownA0h = buf.ReadInt32();
            m_unknownA4h = buf.ReadInt32();
            m_unknownA8h = buf.ReadInt32();
            m_unknownACh = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<SimpleVariables>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            base.WriteData(buf, prm);

            buf.Write(m_closestSafehouseIndex);
            buf.Write(m_fadeInAfterLoad);
            buf.Write(m_unknown04h);
            buf.Write(m_unknown08h);
            buf.Write(m_cameraPosition.X);
            buf.Write(m_cameraPosition.Y);
            buf.Write(m_cameraPosition.Z);
            buf.Write(m_unknown1Ch);
            buf.Write(m_millisecondsPerGameMinute);
            buf.Write(m_lastClockTick);
            buf.Write(m_gameClockMonths);
            buf.Write(m_gameClockDays);
            buf.Write(m_gameClockHours);
            buf.Write(m_gameClockMinutes);
            buf.Write(m_gameClockDayOfWeek);
            buf.Write(m_hasPlayerCheated);
            buf.Write(m_timeInMilliseconds);
            buf.Write(m_frameCounter);
            buf.Write((int) m_oldWeatherType);
            buf.Write((int) m_newWeatherType);
            buf.Write((int) m_forcedWeatherType);
            buf.Write(m_weatherInterpolationValue);
            buf.Write(m_weatherTypeInList);
            buf.Write(m_rain);
            buf.Write(m_cameraCarZoomIndicator);
            buf.Write(m_cameraPedZoomIndicator);
            buf.Write(m_cameraGunZoomIndicator);
            buf.Write(m_unknown6Ch);
            buf.Write(m_unknown70h);
            buf.Write(m_unknown74h);
            buf.Write(m_unknown78h);
            buf.Write(m_unknown7Ch);
            buf.Write(m_maximumWantedLevel);
            buf.Write(m_maximumChaos);
            buf.Write(m_unknown88h);
            buf.Write(m_unknown8Ch);
            buf.Write(m_unknown90h);
            buf.Write(m_targetMarkerHandle);
            buf.Write(m_unknown98h);
            buf.Write(m_unknown9Ch);
            buf.Write(m_unknownA0h);
            buf.Write(m_unknownA4h);
            buf.Write(m_unknownA8h);
            buf.Write(m_unknownACh);

            Debug.Assert(buf.Offset == SizeOf<SimpleVariables>());
        }

        protected override int GetSize(SerializationParams p)
        {
            return 0xB0;
        }
    }
}
