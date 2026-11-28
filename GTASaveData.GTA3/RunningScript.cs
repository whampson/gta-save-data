using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// The saved state of a running mission thread.
    /// </summary>
    [SaveData]
    public partial class RunningScript : SaveDataObject
    {
        /// <summary>
        /// The maximum length of a script name including the NULL terminator.
        /// </summary>
        public const int MaxNameLength = 8;

        /// <summary>
        /// Pointer to the next <c>CRunningScript</c> in the list.
        /// </summary>
        /// <remarks>
        /// Useless value. Game always re-creates the list and does not use
        /// old pointers.
        /// </remarks>
        [SaveDataPropertyName("NextScriptPointer")]
        private uint m_pNextScript; // not loaded

        /// <summary>
        /// Pointer to the previous <c>CRunningScript</c> in the list.
        /// </summary>
        /// <remarks>
        /// Useless value. Game always re-creates the list and does not use
        /// old pointers.
        /// </remarks>
        [SaveDataPropertyName("PrevScriptPointer")]
        private uint m_pPrevScript; // not loaded

        /// <summary>
        /// Script name, as set by opcode 03A4. Length: 8 (NUL-terminated)
        /// </summary>
        private string m_name;

        /// <summary>
        /// Current instruction pointer.
        /// </summary>
        [SaveDataPropertyName("ProgramCounter")]
        private int m_ip;

        /// <summary>
        /// <c>gosub</c> return address stack.
        /// </summary>
        /// <seealso cref="StackIndex"/>
        /// <seealso cref="PushStack(int)"/>
        /// <seealso cref="PopStack"/>
        /// <seealso cref="PeekStack"/>
        /// <seealso cref="IsStackEmpty"/>
        private ObservableArray<int> m_stack;

        /// <summary>
        /// Current stack pointer.
        /// </summary>
        [SaveDataPropertyName("StackIndex")]
        private short m_stackPointer;

        /// <summary>
        /// Local variables, not including the timers.
        /// </summary>
        /// <seealso cref="GetLocal(int)"/>
        /// <seealso cref="GetLocalAsFloat(int)"/>
        /// <seealso cref="SetLocal(int, int)"/>
        /// <seealso cref="SetLocal(int, float)"/>
        [SaveDataPropertyName("Locals")]
        private ObservableArray<int> m_localVariables;

        /// <summary>
        /// Timer #1.
        /// </summary>
        private uint m_timerA;

        /// <summary>
        /// Timer #2.
        /// </summary>
        private uint m_timerB;

        /// <summary>
        /// Comparison flag; result of the last command that updates the flag.
        /// </summary>
        [SaveDataPropertyName("CompareFlag")]
        private bool m_condResult;

        /// <summary>
        /// Indicates that this is a mission script.
        /// </summary>
        private bool m_isMissionScript;

        /// <summary>
        /// When set, bypasses the wake timer, effectively breaking
        /// the script from a wait loop.
        /// </summary>
        private bool m_skipWakeTime;

        /// <summary>
        /// The wakeup timer. The script will resume execution after
        /// the global timer has passed this value, otherwise the
        /// script is considered to be in a wait state.
        /// </summary>
        private uint m_wakeTime;

        /// <summary>
        /// The number of conditions remaining in the current if..and or if..or chain.
        /// </summary>
        private AndOrState m_andOrState;

        /// <summary>
        /// Negated instruction flag. True if the MSB of the current opcode
        /// is set.
        /// </summary>
        private bool m_notFlag;

        /// <summary>
        /// Sets whether the Wasted/Busted check is enabled. Only valid if
        /// <see cref="IsMissionScript"/> is true and <c>$ONMISSION = 1</c>.
        /// </summary>
        private bool m_deathArrestEnabled;

        /// <summary>
        /// Set if the Wasted/Busted check result was true (player is Wasted or Busted).
        /// </summary>
        private bool m_deathArrestExecuted;

        /// <summary>
        /// Similar to <see cref="IsMissionScript"/>. Not sure why R* used two
        /// mission flags. Best to keep this in-line with <see cref="IsMissionScript"/>.
        /// </summary>
        private bool m_missionFlag;

        public RunningScript()
            : this("noname")
        { }

        public RunningScript(string name)
        {
            m_name = name;
            m_stack = new ObservableArray<int>();
            m_localVariables = new ObservableArray<int>();
            m_deathArrestEnabled = true;
        }

        public RunningScript(string name, int ip)
            : this(name)
        {
            m_ip = ip;
        }

        /// <summary>
        /// Checks whether the stack is empty.
        /// </summary>
        public bool IsStackEmpty()
        {
            return StackIndex == 0;
        }

        /// <summary>
        /// Pushes a value onto the stack.
        /// </summary>
        public void PushStack(int value)
        {
            if (Stack.Count <= StackIndex)
            {
                Stack.Add(value);
            }
            else
            {
                Stack[StackIndex] = value;
            }
            StackIndex++;
        }

        /// <summary>
        /// Pops a value from the stack.
        /// </summary>
        public int PopStack()
        {
            return IsStackEmpty()
                ? throw new InvalidOperationException(Strings.Error_InvalidOperation_StackEmpty)
                : Stack[--StackIndex];
        }

        /// <summary>
        /// Gets the value on the top of the stack.
        /// </summary>
        public int PeekStack()
        {
            return IsStackEmpty()
                ? throw new InvalidOperationException(Strings.Error_InvalidOperation_StackEmpty)
                : Stack[StackIndex - 1];
        }

        /// <summary>
        /// Checks whether a given local varialble index is valid.
        /// </summary>
        public bool HasLocal(int index)
        {
            return index >= 0 && index < Locals.Count;
        }

        /// <summary>
        /// Gets the value of a local variable.
        /// </summary>
        public int GetLocal(int index)
        {
            return Locals[index];
        }

        /// <summary>
        /// Gets the value of a local variable as a float.
        /// </summary>
        public float GetLocalAsFloat(int index)
        {
            return BitConverter.ToSingle(BitConverter.GetBytes(Locals[index]), 0);
        }

        /// <summary>
        /// Sets the value of a local variable.
        /// </summary>
        public void SetLocal(int index, int value)
        {
            Locals[index] = value;
        }

        /// <summary>
        /// Sets the value of a local variable as a float.
        /// </summary>
        public void SetLocal(int index, float value)
        {
            Locals[index] = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            m_pNextScript = buf.ReadUInt32();
            m_pPrevScript = buf.ReadUInt32();
            m_name = buf.ReadChars(MaxNameLength);
            m_ip = buf.ReadInt32();
            m_stack = buf.ReadArray<int>(p.StackDepth);
            m_stackPointer = buf.ReadInt16();
            buf.Align4();
            m_localVariables = buf.ReadArray<int>(p.NumLocalVariables);
            m_timerA = buf.ReadUInt32();
            m_timerB = buf.ReadUInt32();
            m_condResult = buf.ReadBool();
            m_isMissionScript = buf.ReadBool();
            m_skipWakeTime = buf.ReadBool();
            buf.Align4();
            m_wakeTime = buf.ReadUInt32();
            m_andOrState = (AndOrState) buf.ReadInt16();
            m_notFlag = buf.ReadBool();
            m_deathArrestEnabled = buf.ReadBool();
            m_deathArrestExecuted = buf.ReadBool();
            m_missionFlag = buf.ReadBool();
            buf.Align4();

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            buf.Write(m_pNextScript);
            buf.Write(m_pPrevScript);
            buf.Write(m_name, MaxNameLength);
            buf.Write(m_ip);
            buf.Write(m_stack, p.StackDepth);
            buf.Write(m_stackPointer);
            buf.Align4();
            buf.Write(m_localVariables, p.NumLocalVariables);
            buf.Write(m_timerA);
            buf.Write(m_timerB);
            buf.Write(m_condResult);
            buf.Write(m_isMissionScript);
            buf.Write(m_skipWakeTime);
            buf.Align4();
            buf.Write(m_wakeTime);
            buf.Write((short) m_andOrState);
            buf.Write(m_notFlag);
            buf.Write(m_deathArrestEnabled);
            buf.Write(m_deathArrestExecuted);
            buf.Write(m_missionFlag);
            buf.Align4();

            Debug.Assert(buf.Offset == GetSize(p));
        }

        protected override int GetSize(SerializationParams prm)
        {
            //// TODO: update this!!!
            //return (prm.IsPS2) ? 0x80 : 0x88;

            GTA3SaveParams p = (GTA3SaveParams) prm;

            return sizeof(uint)
                + sizeof(uint)
                + MaxNameLength
                + sizeof(int)
                + sizeof(int) * p.StackDepth
                + 2 * sizeof(short)
                + sizeof(int) * p.NumLocalVariables
                + 2 * sizeof(int)
                + 4 * sizeof(byte)
                + sizeof(int)
                + sizeof(short)
                + 2 * sizeof(byte)
                + 4 * sizeof(byte);
        }

        public override string ToString()
        {
            return $"{Name}, {ProgramCounter}, Mission = {IsMissionScript}";
        }
    }
}
