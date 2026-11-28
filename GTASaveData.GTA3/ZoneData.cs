using System;
using System.Diagnostics;
using GTASaveData.Helpers;

#pragma warning disable CS0618 // Type or member is obsolete
namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class ZoneData : SaveDataObject
    {
        public const int MaxNumZones = 50;
        public const int MaxNumZoneInfos = 100;
        public const int MaxNumMapZones = 25;
        public const int MaxNumAudioZones = 36;

        private int m_currentZoneIndex;
        private Level m_currentLevel;

        [Obsolete("Not used by the game.")]
        private short m_findIndex;      // useless field

        private ObservableArray<Zone> m_zones;
        private ObservableArray<ZoneInfo> m_zoneInfo;
        private short m_numberOfZones;
        private short m_numberOfZoneInfos;
        private ObservableArray<Zone> m_mapZones;
        private ObservableArray<short> m_audioZones;
        private short m_numberOfMapZones;
        private short m_numberOfAudioZones;

        public ZoneData()
        {
            m_zones = ArrayHelper.CreateArray<Zone>(MaxNumZones);
            m_zoneInfo = ArrayHelper.CreateArray<ZoneInfo>(MaxNumZoneInfos);
            m_mapZones = ArrayHelper.CreateArray<Zone>(MaxNumMapZones);
            m_audioZones = ArrayHelper.CreateArray<short>(MaxNumAudioZones);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "ZNS");

            m_currentZoneIndex = buf.ReadInt32();
            m_currentLevel = (Level) buf.ReadInt32();
            m_findIndex = buf.ReadInt16();
            buf.ReadInt16();
            m_zones = buf.ReadArray<Zone>(MaxNumZones);
            m_zoneInfo = buf.ReadArray<ZoneInfo>(MaxNumZoneInfos);
            m_numberOfZones = buf.ReadInt16();
            m_numberOfZoneInfos = buf.ReadInt16();
            m_mapZones = buf.ReadArray<Zone>(MaxNumMapZones);
            m_audioZones = buf.ReadArray<short>(MaxNumAudioZones);
            m_numberOfMapZones = buf.ReadInt16();
            m_numberOfAudioZones = buf.ReadInt16();

            Debug.Assert(buf.Offset == size + SaveHelper.BlockHeaderSize);
            Debug.Assert(size == SizeOf<ZoneData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "ZNS", SizeOf<ZoneData>() - SaveHelper.BlockHeaderSize);

            buf.Write(m_currentZoneIndex);
            buf.Write((int) m_currentLevel);
            buf.Write(m_findIndex);
            buf.Write((short) 0);
            buf.Write(m_zones, MaxNumZones);
            buf.Write(m_zoneInfo, MaxNumZoneInfos);
            buf.Write(m_numberOfZones);
            buf.Write(m_numberOfZoneInfos);
            buf.Write(m_mapZones, MaxNumMapZones);
            buf.Write(m_audioZones, MaxNumAudioZones);
            buf.Write(m_numberOfMapZones);
            buf.Write(m_numberOfAudioZones);

            Debug.Assert(buf.Offset == SizeOf<ZoneData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x2774;
        }
    }
}
#pragma warning restore CS0618 // Type or member is obsolete
