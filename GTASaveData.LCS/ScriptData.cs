using GTASaveData.Helpers;
using GTASaveData.Interfaces;
using GTASaveData.JsonConverters;
using GTASaveData.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class ScriptData : SaveDataObject
    {
        public const int NumCollectives = 32;
        public const int NumBuildingSwaps = 80;
        public const int NumInvisibilitySettings = 52;

        private const int ScriptDataSize = 0x6B8;

        [JsonConverter(typeof(IntArrayConverter))]
        private ObservableArray<int> m_globals;

        private int m_onAMissionFlag;
        private int m_lastMissionPassedTime;
        private ObservableArray<Collective> m_collectives;    // not used
        private int m_nextFreeCollectiveIndex;      // not used

        [SaveDataPropertyName("BuildingSwaps")]
        private ObservableArray<BuildingSwap> m_buildingSwapArray;

        [SaveDataPropertyName("InvisibilitySettings")]
        private ObservableArray<InvisibleObject> m_invisibilitySettingArray;

        private bool m_usingAMultiScriptFile;
        private bool m_playerHasMetDebbieHarry;
        private int m_mainScriptSize;
        private int m_largestMissionScriptSize;
        private short m_numberOfMissionScripts;

        [SaveDataPropertyName("RunningScripts")]
        private ObservableArray<RunningScript> m_activeScripts;

        public ScriptData()
        {
            m_globals = new ObservableArray<int>();
            m_collectives = ArrayHelper.CreateArray<Collective>(NumCollectives);
            m_buildingSwapArray = ArrayHelper.CreateArray<BuildingSwap>(NumBuildingSwaps);
            m_invisibilitySettingArray = ArrayHelper.CreateArray<InvisibleObject>(NumInvisibilitySettings);
            m_activeScripts = new ObservableArray<RunningScript>();
        }

        public RunningScript GetThread(string name)
        {
            return RunningScripts.FirstOrDefault(x => x.Name == name);
        }

        public int GetGlobal(int index)
        {
            return Globals[index];
        }

        public float GetGlobalAsFloat(int index)
        {
            byte[] floatBits = BitConverter.GetBytes(GetGlobal(index));
            return BitConverter.ToSingle(floatBits, 0);
        }

        public void SetGlobal(int index, int value)
        {
            Globals[index] = value;
        }

        public void SetGlobal(int index, float value)
        {
            byte[] floatBits = BitConverter.GetBytes(value);
            Globals[index] = BitConverter.ToInt32(floatBits, 0);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "SCR");

            int varSpace = buf.ReadInt32();
            m_globals = buf.ReadArray<int>(varSpace / sizeof(int));
            buf.Align4();
            int scriptDataSize = buf.ReadInt32();
            Debug.Assert(scriptDataSize == ScriptDataSize);
            m_onAMissionFlag = buf.ReadInt32();
            m_lastMissionPassedTime = buf.ReadInt32();
            m_collectives = buf.ReadArray<Collective>(NumCollectives);
            m_nextFreeCollectiveIndex = buf.ReadInt32();
            m_buildingSwapArray = buf.ReadArray<BuildingSwap>(NumBuildingSwaps);
            m_invisibilitySettingArray = buf.ReadArray<InvisibleObject>(NumInvisibilitySettings);
            m_usingAMultiScriptFile = buf.ReadBool();
            m_playerHasMetDebbieHarry = buf.ReadBool();
            buf.ReadUInt16();
            m_mainScriptSize = buf.ReadInt32();
            m_largestMissionScriptSize = buf.ReadInt32();
            m_numberOfMissionScripts = buf.ReadInt16();
            buf.ReadUInt16();
            int runningScripts = buf.ReadInt32();
            m_activeScripts = buf.ReadArray<RunningScript>(runningScripts);

            Debug.Assert(buf.Offset == size + SaveHelper.BlockHeaderSize);
            Debug.Assert(size == SizeOf(this, param) - SaveHelper.BlockHeaderSize);
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            int size = SizeOf(this, param);
            SaveHelper.WriteBlockHeader(buf, "SCR", size - SaveHelper.BlockHeaderSize);

            buf.Write(m_globals.Count * sizeof(int));
            buf.Write(m_globals);
            buf.Align4();
            buf.Write(ScriptDataSize);      // wrong value in save, actual size is +0x104
            buf.Write(m_onAMissionFlag);
            buf.Write(m_lastMissionPassedTime);
            buf.Write(m_collectives, NumCollectives);
            buf.Write(m_nextFreeCollectiveIndex);
            buf.Write(m_buildingSwapArray, NumBuildingSwaps);
            buf.Write(m_invisibilitySettingArray, NumInvisibilitySettings);
            buf.Write(m_usingAMultiScriptFile);
            buf.Write(m_playerHasMetDebbieHarry);
            buf.Write((short) 0);
            buf.Write(m_mainScriptSize);
            buf.Write(m_largestMissionScriptSize);
            buf.Write(m_numberOfMissionScripts);
            buf.Write((short) 0);
            buf.Write(m_activeScripts.Count);
            buf.Write(m_activeScripts);

            Debug.Assert(buf.Offset == size);
        }

        protected override int GetSize(SerializationParams p)
        {
            return SizeOf<RunningScript>(p) * m_activeScripts.Count
                + m_globals.Count * sizeof(int)
                + ScriptDataSize + 0x104
                + SaveHelper.BlockHeaderSize
                + 3 * sizeof(int);
        }
    }
}