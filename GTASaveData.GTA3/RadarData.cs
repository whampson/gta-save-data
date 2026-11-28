using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class RadarData : TaggedBlock<RadarData>,
        IEnumerable<RadarBlip>
    {
        public const int MaxNumRadarBlips = 32;

        protected override string BlockTag => "RDR";

        private ObservableArray<RadarBlip> m_radarBlips;

        public RadarData()
        {
            m_radarBlips = ArrayHelper.CreateArray<RadarBlip>(MaxNumRadarBlips);
        }

        public void DisableBlip(int index)
        {
            if (index < 0) return;

            RadarBlip b = RadarBlips[index];
            Debug.Assert(b.Index == index);

            b.InUse = false;
            b.Type = RadarBlipType.None;
            b.Display = RadarBlipDisplay.None;
            b.Sprite = RadarBlipSprite.None;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            int size = ReadBlockHeader(buf);
            m_radarBlips = buf.ReadArray<RadarBlip>(MaxNumRadarBlips);

            VerifyBlockSize(buf, size);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            WriteBlockHeader(buf);
            buf.Write(m_radarBlips, MaxNumRadarBlips);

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
