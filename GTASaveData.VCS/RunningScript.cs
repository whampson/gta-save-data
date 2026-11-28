using GTASaveData.Interfaces;
using GTASaveData.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.VCS
{
    [SaveData]
    public partial class RunningScript : SaveDataObject
    {
        public const int MaxNameLength = 8;
        public const int MaxStackDepth = 16;
        public const int NumLocalVariables = 103;       // hmmm... 103 is a weird number

        [SaveDataPropertyName("NextScriptPointer")]
        private uint m_pNextScript;

        [SaveDataPropertyName("PrevScriptPointer")]
        private uint m_pPrevScript;

        private int m_id;

        [SaveDataPropertyName("Field10h")]
        private int m_unknown10h;

        [SaveDataPropertyName("InstructionPointer")]
        private int m_ip;

        private ObservableArray<int> m_stack;
        private short m_stackPointer;

        [JsonConverter(typeof(IntArrayConverter))]
        [SaveDataPropertyName("Locals")]
        private ObservableArray<int> m_localVariables;

        private uint m_timerA;
        private uint m_timerB;

        [SaveDataPropertyName("Field1FCh")]
        private int m_unknown1FCh;

        private uint m_wakeTime;

        [SaveDataPropertyName("Field204h")]
        private int m_unknown204h;

        [SaveDataPropertyName("Field208h")]
        private int m_unknown208h;

        [SaveDataPropertyName("Field20Ch")]
        private byte m_unknown20Ch;

        [SaveDataPropertyName("Field20Dh")]
        private byte m_unknown20Dh;

        [SaveDataPropertyName("Field20Eh")]
        private byte m_unknown20Eh;

        private string m_name;

        [SaveDataPropertyName("Field217h")]
        private byte m_unknown217h;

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
            m_pNextScript = buf.ReadUInt32();
            m_pPrevScript = buf.ReadUInt32();
            m_id = buf.ReadInt32();
            m_unknown10h = buf.ReadInt32();
            m_ip = buf.ReadInt32();
            m_stack = buf.ReadArray<int>(MaxStackDepth);
            m_stackPointer = buf.ReadInt16();
            buf.Skip(2);
            m_localVariables = buf.ReadArray<int>(NumLocalVariables);
            m_timerA = buf.ReadUInt32();
            m_timerB = buf.ReadUInt32();
            m_unknown1FCh = buf.ReadInt32();
            m_wakeTime = buf.ReadUInt32();
            m_unknown204h = buf.ReadInt32();
            m_unknown208h = buf.ReadInt32();
            m_unknown20Ch = buf.ReadByte();
            m_unknown20Dh = buf.ReadByte();
            m_unknown20Eh = buf.ReadByte();
            m_name = buf.ReadChars(MaxNameLength);
            m_unknown217h = buf.ReadByte();

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write(m_pNextScript);
            buf.Write(m_pPrevScript);
            buf.Write(m_id);
            buf.Write(m_unknown10h);
            buf.Write(m_ip);
            buf.Write(m_stack, MaxStackDepth);
            buf.Write(m_stackPointer);
            buf.Skip(2);
            buf.Write(m_localVariables, NumLocalVariables);
            buf.Write(m_timerA);
            buf.Write(m_timerB);
            buf.Write(m_unknown1FCh);
            buf.Write(m_wakeTime);
            buf.Write(m_unknown204h);
            buf.Write(m_unknown208h);
            buf.Write(m_unknown20Ch);
            buf.Write(m_unknown20Dh);
            buf.Write(m_unknown20Eh);
            buf.Write(m_name, MaxNameLength);
            buf.Write(m_unknown217h);

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override int GetSize(SerializationParams p)
        {
            return 0x218;
        }
    }
}
#pragma warning restore CS0618 // Type or member is obsolete
