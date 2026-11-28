using GTASaveData.Interfaces;
using GTASaveData.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class RunningScript : SaveDataObject
    {
        public const int MaxNameLength = 8;
        public const int MaxStackDepth = 16;
        public const int NumLocalVariables = 104;
        public const int Size32 = 0x21C;
        public const int Size64 = 0x228;

        [SaveDataPropertyName("NextScriptPointer")]
        private ulong m_pNextScript; // not loaded

        [SaveDataPropertyName("PrevScriptPointer")]
        private ulong m_pPrevScript; // not loaded

        private int m_id;
        private string m_name;

        [SaveDataPropertyName("ProgramCounter")]
        private int m_ip;

        private ObservableArray<int> m_stack;
        private short m_stackPointer;

        [JsonConverter(typeof(IntArrayConverter))]
        [SaveDataPropertyName("Locals")]
        private ObservableArray<int> m_localVariables;

        private uint m_timerA;
        private uint m_timerB;
        private int m_field210h;
        private byte m_field214h;

        [SaveDataPropertyName("ConditionResult")]
        private bool m_condResult;

        private bool m_isMissionScript;
        private bool m_clearMessages;
        private uint m_wakeTime;
        private short m_andOrState;
        private bool m_notFlag;

        [SaveDataPropertyName("WastedBustedCheckEnabled")]
        private bool m_deathArrestEnabled;

        [SaveDataPropertyName("WastedBustedCheckResult")]
        private bool m_deathArrestExecuted;

        private bool m_missionFlag;

        public RunningScript()
        {
            m_name = "noname";
            m_stack = ArrayHelper.CreateArray<int>(MaxStackDepth);
            m_localVariables = ArrayHelper.CreateArray<int>(NumLocalVariables);
        }

        public void PushStack(int value)
        {
            if (StackPointer + 1 >= Stack.Count)
            {
                Stack.Add(value);
                StackPointer++;
            }
            else
            {
                Stack[StackPointer++] = value;
            }
        }

        public int PopStack()
        {
            if (StackPointer == 0)
            {
                throw new InvalidOperationException(Strings.Error_InvalidOperation_StackEmpty);
            }
            return Stack[--StackPointer];
        }

        public int PeekStack()
        {
            if (StackPointer == 0)
            {
                throw new InvalidOperationException(Strings.Error_InvalidOperation_StackEmpty);
            }
            return Stack[StackPointer - 1];
        }

        public void SetLocal(int index, int value)
        {
            Locals[index] = value;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;
            bool is64 = param.IsMobile64;

            m_pNextScript = is64 ? buf.ReadUInt64() : buf.ReadUInt32();
            m_pPrevScript = is64 ? buf.ReadUInt64() : buf.ReadUInt32();
            m_id = buf.ReadInt32();
            buf.ReadInt32();
            m_name = buf.ReadChars(MaxNameLength);
            m_ip = buf.ReadInt32();
            m_stack = buf.ReadArray<int>(MaxStackDepth);
            m_stackPointer = buf.ReadInt16();
            buf.Skip(2);
            m_localVariables = buf.ReadArray<int>(NumLocalVariables);
            m_timerA = buf.ReadUInt32();
            m_timerB = buf.ReadUInt32();
            m_field210h = buf.ReadInt32();
            m_field214h = buf.ReadByte();
            m_condResult = buf.ReadBool();
            m_isMissionScript = buf.ReadBool();
            m_clearMessages = buf.ReadBool();
            m_wakeTime = buf.ReadUInt32();
            m_andOrState = buf.ReadInt16();
            m_notFlag = buf.ReadBool();
            m_deathArrestEnabled = buf.ReadBool();
            m_deathArrestExecuted = buf.ReadBool();
            m_missionFlag = buf.ReadBool();
            buf.Skip(2);
            if (is64) buf.ReadInt32();

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;
            bool is64 = param.IsMobile64;

            if (is64)
            {
                buf.Write(m_pNextScript);
                buf.Write(m_pPrevScript);
            }
            else
            {
                buf.Write((uint) m_pNextScript);
                buf.Write((uint) m_pPrevScript);
            }
            buf.Write(m_id);
            buf.Write(0);
            buf.Write(m_name, MaxNameLength);
            buf.Write(m_ip);
            buf.Write(m_stack, MaxStackDepth);
            buf.Write(m_stackPointer);
            buf.Skip(2);
            buf.Write(m_localVariables, NumLocalVariables);
            buf.Write(m_timerA);
            buf.Write(m_timerB);
            buf.Write(m_field210h);
            buf.Write(m_field214h);
            buf.Write(m_condResult);
            buf.Write(m_isMissionScript);
            buf.Write(m_clearMessages);
            buf.Write(m_wakeTime);
            buf.Write(m_andOrState);
            buf.Write(m_notFlag);
            buf.Write(m_deathArrestEnabled);
            buf.Write(m_deathArrestExecuted);
            buf.Write(m_missionFlag);
            buf.Skip(2);
            if (is64) buf.Write(0);

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            Debug.Assert(Size64 == Size32 + (3 * sizeof(int)));

            return (p as LCSSaveParams).IsMobile64
                ? Size64 : Size32;
        }
    }
}
