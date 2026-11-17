using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GTASaveData.Helpers;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class RadarData : SaveDataObject,
        IEnumerable<RadarBlip>
    {
        public const int MaxNumRadarBlips = 32;

        private ObservableArray<RadarBlip> m_radarBlips;

        public ObservableArray<RadarBlip> RadarBlips
        {
            get { return m_radarBlips; }
            set { m_radarBlips = value; OnPropertyChanged(); }
        }

        public RadarData()
        {
            RadarBlips = ArrayHelper.CreateArray<RadarBlip>(MaxNumRadarBlips);
        }

        public void DisableBlip(int index)
        {
            if (index < 0) return;

            RadarBlip b = RadarBlips[index];
            Debug.Assert(b.Index == index);

            b.IsInUse = false;
            b.Type = RadarBlipType.None;
            b.Display = RadarBlipDisplay.None;
            b.Sprite = RadarBlipSprite.None;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "RDR");
            RadarBlips = buf.ReadArray<RadarBlip>(MaxNumRadarBlips);

            Debug.Assert(buf.Offset == size + SaveHelper.BlockHeaderSize);
            Debug.Assert(size == SizeOf<RadarData>() - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            SaveHelper.WriteBlockHeader(buf, "RDR", SizeOf<RadarData>() - SaveHelper.BlockHeaderSize);
            buf.Write(RadarBlips, MaxNumRadarBlips);

            Debug.Assert(buf.Offset == SizeOf<RadarData>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x608;
        }

        public IEnumerator<RadarBlip> GetEnumerator()
        {
            return RadarBlips.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
