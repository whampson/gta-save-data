using GTASaveData.Helpers;
using GTASaveData.Interfaces;
using GTASaveData.JsonConverters;
using GTASaveData.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#pragma warning disable CS0618 // Type or member is obsolete
namespace GTASaveData.VCS
{
    [SaveData]
    public partial class ScriptData : SaveDataObject
    {
        public const int NumCollectives = 32;
        public const int NumBuildingSwaps = 80;
        public const int NumInvisibilitySettings = 52;

        private const int ScriptDataSize = 0x6B8;

        // TODO: port from LCS

        // Only the global variables are editable :(

        [JsonConverter(typeof(IntArrayConverter))]
        private ObservableArray<int> m_globals;

        [Obsolete("Not loaded by the game.")]
        private int m_onAMissionFlag;

        [Obsolete("Not loaded by the game.")]
        private uint m_lastMissionPassedTime;

        [Obsolete("Not loaded by the game.")]
        [SaveDataPropertyName("BuildingSwaps")]
        private ObservableArray<BuildingSwap> m_buildingSwapArray;

        [Obsolete("Not loaded by the game.")]
        [SaveDataPropertyName("InvisibilitySettings")]
        private ObservableArray<InvisibleObject> m_invisibilitySettingArray;

        [Obsolete("Not loaded by the game.")]
        private bool m_usingAMultiScriptFile;

        [Obsolete("Not loaded by the game.")]
        private bool m_playerHasMetDebbieHarry;

        [Obsolete("Not loaded by the game.")]
        private int m_mainScriptSize;

        [Obsolete("Not loaded by the game.")]
        private int m_largestMissionScriptSize;

        [Obsolete("Not loaded by the game.")]
        private short m_numberOfMissionScripts;

        [Obsolete("Not loaded by the game.")]
        [SaveDataPropertyName("Threads")]
        private ObservableArray<RunningScript> m_activeScripts;

        public ScriptData()
        {
            m_globals = new ObservableArray<int>();
            m_buildingSwapArray = ArrayHelper.CreateArray<BuildingSwap>(NumBuildingSwaps);
            m_invisibilitySettingArray = ArrayHelper.CreateArray<InvisibleObject>(NumInvisibilitySettings);
            m_activeScripts = new ObservableArray<RunningScript>();
        }

        public RunningScript GetThread(string name)
        {
            return Threads.Where(x => x.Name == name).FirstOrDefault();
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
            VCSSaveParams param = p as VCSSaveParams;

            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            Debug.Assert(tag == "SCR");

            int varSpace = buf.ReadInt32();
            m_globals = buf.ReadArray<int>(varSpace / sizeof(int));
            buf.Align4();
            int scriptDataSize = buf.ReadInt32();
            Debug.Assert(scriptDataSize == ScriptDataSize);
            m_onAMissionFlag = buf.ReadInt32();
            m_lastMissionPassedTime = buf.ReadUInt32();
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
            VCSSaveParams param = p as VCSSaveParams;

            int size = SizeOf(this, param);
            SaveHelper.WriteBlockHeader(buf, "SCR", size - SaveHelper.BlockHeaderSize);

            buf.Write(m_globals.Count * sizeof(int));
            buf.Write(m_globals);
            buf.Align4();
            buf.Write(ScriptDataSize);
            buf.Write(m_onAMissionFlag);
            buf.Write(m_lastMissionPassedTime);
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
                + ScriptDataSize
                + SaveHelper.BlockHeaderSize
                + 3 * sizeof(int);
        }
    }
}
#pragma warning restore CS0618 // Type or member is obsolete