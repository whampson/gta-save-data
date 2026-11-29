using GTASaveData.Types;
using GTASaveData.Helpers;
using GTASaveData.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using GTASaveData.Extensions;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// The data block in GTA3 save files that stores mission script state.
    /// </summary>
    [SaveData]
    public partial class ScriptBlock : TaggedBlock<ScriptBlock>
    {
        protected override string BlockTag => "SCR";

        /// <summary>
        /// The number of bytes a GXT key occupies in mission script code.
        /// </summary>
        public const int KeyLengthInScript = 8;

        /// <summary>
        /// MAIN.SCM metadata including label names, global variable names, and
        /// mission offsets.
        /// </summary>
        /// <remarks>
        /// This data is only available on saves compatible with
        /// <i>Grand Theft Auto III - The Definitive Edition</i>.
        /// </remarks>
        private ScriptInfo m_scriptInfo;

        /// <summary>
        /// A chunk of <c>MAIN.SCM</c> which normally stores the game's global variables.
        /// </summary>
        /// <remarks>
        /// When the game is saved, the first chunk of <c>MAIN.SCM</c> from the
        /// game's memory is saved in this array. This chunk is normally used to
        /// store the global variables. Each DWORD in this area represents one global
        /// variable, except for the first two, which are used to store the total size
        /// of the space. When the game is loaded from a save file, the global variable
        /// space from the save is pasted over the game's in-memory copy of <c>MAIN.SCM</c>.
        /// <para>
        /// This leaves room for an interesting exploit; the game does not do any size-checking
        /// when loading this buffer into memory, meaning we can make it as large as we want
        /// (or as large as the save file permits) and insert our own SCM code! This is why
        /// this variable is called <c>ScriptSpace</c>. The function
        /// <see cref="SetGlobalVariableSpaceSize(int)"/> can be used to control how much of
        /// the script space is used for global variables. Everything in the buffer that follows
        /// after the global variables can be used for run-once SCM code. If you want SCM code to
        /// persist in the save, insert it within the global variable space, but be sure not to
        /// trample over any existing variables if you still want the missions to function normally
        /// alongside your custom code. Happy hacking! :)
        /// </para>
        /// </remarks>
        /// <seealso cref="GrowScriptSpace(int)"/>
        /// <seealso cref="ShrinkScriptSpace(int)"/>
        /// <seealso cref="GetScriptSpaceSize"/>
        /// <seealso cref="GetGlobalVariableSpaceSize"/>
        /// <seealso cref="SetGlobalVariableSpaceSize(int)"/>
        /// <seealso cref="Read1ByteFromScript(int)"/>
        /// <seealso cref="Read2BytesFromScript(int)"/>
        /// <seealso cref="Read4BytesFromScript(int)"/>
        /// <seealso cref="ReadFloatFromScript(int)"/>
        /// <seealso cref="ReadTextLabelFromScript(int)"/>
        /// <seealso cref="Write1ByteToScript(int, byte)"/>
        /// <seealso cref="Write2BytesToScript(int, short)"/>
        /// <seealso cref="Write4BytesToScript(int, int)"/>
        /// <seealso cref="WriteFloatToScript(int, float)"/>
        /// <seealso cref="WriteTextLabelToScript(int, string)"/>
        [JsonConverter(typeof(ByteArrayConverter))]
        private ObservableArray<byte> m_scriptSpace;

        /// <summary>
        /// The offset in <see cref="ScriptSpace"/> of the $ONMISSION variable.
        /// </summary>
        private int m_onAMissionFlag;

        /// <summary>
        /// Data for a cut feature that would have shown a different wasted/busted message
        /// for each mission contact when the player died or got busted on a mission.
        /// </summary>
        /// <remarks>
        /// This data is not used in the vanilla game.
        /// </remarks>
        private ObservableArray<Contact> m_contacts;

        /// <summary>
        /// Data for an unused feature related to peds.
        /// </summary>
        /// <remarks>
        /// This data is not used in the vanilla game (to my knowledge).
        /// </remarks>
        private ObservableArray<Collective> m_collectives;    // not used

        /// <summary>
        /// The next available index in the <see cref="Collectives"/> array.
        /// </summary>
        /// <remarks>
        /// This data is not used in the vanilla game (to my knowledge).
        /// </remarks>
        private int m_nextFreeCollectiveIndex;      // not used

        /// <summary>
        /// Building model info for script-controlled building model swaps.
        /// (e.g. Callahan Bridge parts, Triad fish factory, Yakuza cafe)
        /// </summary>
        [SaveDataPropertyName("BuildingSwaps")]
        private ObservableArray<BuildingSwap> m_buildingSwapArray;

        /// <summary>
        /// Model info for objects whose visibility is controlled by the script.
        /// (e.g. bridge barriers)
        /// </summary>
        [SaveDataPropertyName("InvisibilitySettings")]
        private ObservableArray<InvisibleObject> m_invisibilitySettingArray;

        /// <summary>
        /// Indicates whether the game script was compiled from multiple smaller scripts.
        /// </summary>
        /// <remarks>
        /// This should be set to true in a vanilla game.
        /// </remarks>
        private bool m_usingAMultiScriptFile;

        /// <summary>
        /// The size of the 'MAIN' script code in bytes.
        /// </summary>
        private int m_mainScriptSize;

        /// <summary>
        /// The size of the largest mission script code in bytes.
        /// </summary>
        private int m_largestMissionScriptSize;

        /// <summary>
        /// The total number of mission scripts compiled into MAIN.SCM.
        /// </summary>
        private short m_numberOfMissionScripts;

        /// <summary>
        /// The saved state of every active mission script.
        /// </summary>
        [SaveDataPropertyName("RunningScripts")]
        private ObservableArray<RunningScript> m_activeScripts;

        /// <summary>
        /// Global variables list.
        /// </summary>
        /// <remarks>
        /// Each global variable is a DWORD from the <see cref="ScriptSpace"/>.
        /// Control the number of globals by calling <see cref="SetGlobalVariableSpaceSize(int)"/>.
        /// </remarks>
        /// <seealso cref="GetGlobalVariable(int)"/>
        /// <seealso cref="SetGlobalVariable(int, int)"/>
        /// <seealso cref="SetGlobalVariable(int, float)"/>
        /// <seealso cref="GetGlobalVariableSpaceSize"/>
        /// <seealso cref="SetGlobalVariableSpaceSize(int)"/>
        [JsonIgnore]
        public IEnumerable<int> GlobalVariables
        {
            get
            {
                for (int i = 0; i < GetGlobalVariableSpaceSize() / 4; i++)
                {
                    yield return GetGlobalVariable(i);
                }
            }
        }

        public ScriptBlock()
        {
            m_scriptInfo = new ScriptInfo();
            m_scriptSpace = new ObservableArray<byte>();
            m_contacts = new ObservableArray<Contact>();
            m_collectives = new ObservableArray<Collective>();
            m_buildingSwapArray = new ObservableArray<BuildingSwap>();
            m_invisibilitySettingArray = new ObservableArray<InvisibleObject>();
            m_activeScripts = new ObservableArray<RunningScript>();
        }

        /// <summary>
        /// Returns the first building swap object containing the specified model,
        /// or <c>null</c> if none exist.
        /// </summary>
        public BuildingSwap FindBuildingSwap(int model)
        {
            return BuildingSwaps.FirstOrDefault(x => x.OldModel == model || x.NewModel == model);
        }

        /// <summary>
        /// Returns the first building swap object containing the specified handle,
        /// or <c>null</c> if none exist.
        /// </summary>
        public BuildingSwap FindBuildingSwapByHandle(int handle)
        {
            return BuildingSwaps.FirstOrDefault(x => x.Handle == handle);
        }

        /// <summary>
        /// Returns the next available building swap object,
        /// or <c>null</c> if none exist.
        /// </summary>
        public BuildingSwap FindNextFreeBuildingSwapSlot()
        {
            return FindBuildingSwapByHandle(0);
        }

        /// <summary>
        /// Replaces a building model.
        /// </summary>
        /// <param name="handle">The building pool handle.</param>
        /// <param name="oldModel">The old building model number.</param>
        /// <param name="newModel">the new building model number.</param>
        public void SwapBuildingModel(int handle, int oldModel, int newModel)
        {
            BuildingSwap swap = FindBuildingSwapByHandle(handle);
            if (swap != null)
            {
                if (oldModel == newModel)
                {
                    swap.Clear();
                    return;
                }
                swap.Type = EntityClassType.Building;
                swap.OldModel = oldModel;
                swap.NewModel = newModel;
                return;
            }

            swap = FindNextFreeBuildingSwapSlot();
            if (swap != null && oldModel != newModel)
            {
                swap.Handle = handle;
                swap.Type = EntityClassType.Building;
                swap.OldModel = oldModel;
                swap.NewModel = newModel;
            }
        }

        /// <summary>
        /// Finds the invisible object containing the matching handle, or <c>null</c> if none exist.
        /// </summary>
        public InvisibleObject FindInvisibleObject(int handle)
        {
            return InvisibilitySettings.FirstOrDefault(x => x.Handle == handle);
        }

        /// <summary>
        /// Finds the next available invisible object, or <c>null</c> if none exist.
        /// </summary>
        public InvisibleObject FindNextFreeInvisibleObjectSlot()
        {
            return FindInvisibleObject(0);
        }

        /// <summary>
        /// Changes a building's visibility.
        /// </summary>
        public void SetBuildingVisibility(int handle, bool visible)
        {
            SetEntityVisibility(EntityClassType.Building, handle, visible);
        }

        /// <summary>
        /// Changes an object's visibility.
        /// </summary>
        public void SetEntityVisibility(EntityClassType type, int handle, bool visible)
        {
            if (visible)
            {
                InvisibleObject obj = FindInvisibleObject(handle);
                if (obj != null)
                {
                    obj.Clear();
                }
            }
            else
            {
                InvisibleObject obj = FindNextFreeInvisibleObjectSlot();
                if (obj != null)
                {
                    obj.Handle = handle;
                    obj.Type = type;
                }
            }
        }

        /// <summary>
        /// Adds a new <see cref="RunningScript"/> to the running scripts array.
        /// </summary>
        /// <param name="ip">The initial instruction pointer.</param>
        /// <returns>The newly-created <see cref="RunningScript"/>.</returns>
        public RunningScript StartNewScript(int ip)
        {
            RunningScript script = new RunningScript() { ProgramCounter = ip };
            RunningScripts.Add(script);

            return script;
        }

        /// <summary>
        /// Returns the <see cref="RunningScript"/> with the specified name,
        /// or null if none can be found. NOTE: if multiple scripts share
        /// a name, the first script in the list with the matching name will
        /// be returned.
        /// </summary>
        public RunningScript GetRunningScriptByName(string name)
        {
            return RunningScripts.FirstOrDefault(x => x.Name == name);
        }

        /// <summary>
        /// Grows or shrinks the <see cref="ScriptSpace"/> by the
        /// specified amount. An <paramref name="amount"/> greater
        /// than zero will expand, while an <paramref name="amount"/>
        /// less than zero will shrink.
        /// </summary>
        /// <remarks>
        /// The game may crash or fail to load the save file if the
        /// script space is too large.
        /// </remarks>
        public int GrowScriptSpace(int amount)
        {
            return amount >= 0
                ? ResizeScriptSpace(amount)
                : throw new ArgumentOutOfRangeException(nameof(amount));
        }

        /// <summary>
        /// Grows or shrinks the <see cref="ScriptSpace"/> by the
        /// specified amount. An <paramref name="amount"/> greater
        /// than zero will expand, while an <paramref name="amount"/>
        /// less than zero will shrink.
        /// </summary>
        /// <remarks>
        /// The game may crash or fail to load the save file if the
        /// script space is too large.
        /// </remarks>
        public int ShrinkScriptSpace(int amount)
        {
            return amount >= 0
                ? ResizeScriptSpace(-amount)
                : throw new ArgumentOutOfRangeException(nameof(amount));
        }

        private int ResizeScriptSpace(int amount)
        {
            int oldSize = ScriptSpace.Count;
            int newSize = oldSize + amount;
            byte[] newSciptSpace = new byte[newSize];

            ScriptSpace.CopyTo(0, newSciptSpace, 0, Math.Min(oldSize, newSize));
            ScriptSpace = newSciptSpace;
            return newSize;
        }

        /// <summary>
        /// Gets the total size of the saved script space.
        /// </summary>
        /// <returns></returns>
        public int GetScriptSpaceSize()
        {
            return ScriptSpace.Count;
        }

        /// <summary>
        /// Gets the size of the global variable pool in the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <remarks>
        /// By default, this is equal to the size of the script space,
        /// but this value can be manipulated to separate global variable
        /// space from injected script code. This value occupies global variable
        /// indices 0 and 1, hence why these are not valid global variables.
        /// </remarks>
        public int GetGlobalVariableSpaceSize()
        {
            return Read4BytesFromScript(3);
        }

        /// <summary>
        /// Sets the size of the global variable pool in the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <remarks>
        /// By default, this is equal to the size of the script space,
        /// but this value can be manipulated to separate global variable
        /// space from injected script code. This value occupies global variable
        /// indices 0 and 1, hence why these are not valid global variables.
        /// </remarks>
        public void SetGlobalVariableSpaceSize(int size)
        {
            // Globals, object names, and some script info are stored in MAIN.SCM
            // in header chunks before any actual script code. Each chunk starts with a
            // 'GOTO <next_chunk_address>' command so the command processor can skip
            // over these chunks when the game initializes. In a bit of a clever design,
            // the game derives the size of the global variable chunk from the GOTO
            // address stored at the start of the chunk (this is why you can't use
            // global variables 0 and 1). The GOTO opcode takes up the first two bytes,
            // followed by the operand type for one byte, and finally a four-byte address
            // beginning at offset 3. (02 00 01 xx xx xx xx)
            Write4BytesToScript(3, size);
        }

        /// <summary>
        /// Gets the value of a global variable.
        /// </summary>
        public int GetGlobalVariable(int index)
        {
            return Read4BytesFromScript(index * 4);
        }

        /// <summary>
        /// Gets the value of a global variable as a float.
        /// </summary>
        public float GetGlobalVariableFloat(int index)
        {
            int bits = Read4BytesFromScript(index * 4);
            return BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
        }

        /// <summary>
        /// Sets the value of a global variable.
        /// </summary>
        public void SetGlobalVariable(int index, int value)
        {
            Write4BytesToScript(index * 4, value);
        }

        /// <summary>
        /// Sets the value of a global variable as a float.
        /// </summary>
        public void SetGlobalVariable(int index, float value)
        {
            int bits = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);
            Write4BytesToScript(index * 4, bits);
        }

        /// <summary>
        /// Gets the value of the <c>$ONMISSION</c> variable.
        /// </summary>
        public bool GetPlayerIsOnAMission()
        {
            return Read4BytesFromScript(OnAMissionFlag) == 1;
        }

        /// <summary>
        /// Sets the value of the <c>$ONMISSION</c> variable.
        /// </summary>
        public void SetPlayerIsOnAMission(bool onMission)
        {
            Write4BytesToScript(OnAMissionFlag, (onMission) ? 1 : 0);
        }

        /// <summary>
        /// Reads a 4-byte value from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        public int Read4BytesFromScript(int ip)
        {
            _ = Read4BytesFromScript(ip, out int value);
            return value;
        }

        /// <summary>
        /// Reads a 4-byte value from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value read.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int Read4BytesFromScript(int ip, out int value)
        {
            value = ScriptSpace[ip++]
                | ScriptSpace[ip++] << 8
                | ScriptSpace[ip++] << 16
                | ScriptSpace[ip++] << 24;
            return 4;
        }

        /// <summary>
        /// Reads a 2-byte value from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        public short Read2BytesFromScript(int ip)
        {
            _ = Read2BytesFromScript(ip, out short value);
            return value;
        }

        /// <summary>
        /// Reads a 2-byte value from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value read.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int Read2BytesFromScript(int ip, out short value)
        {
            value = (short) (ScriptSpace[ip++] | ScriptSpace[ip++] << 8);
            return 2;
        }

        /// <summary>
        /// Reads a 1-byte value from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        public byte Read1ByteFromScript(int ip)
        {
            _ = Read1ByteFromScript(ip, out byte value);
            return value;
        }

        /// <summary>
        /// Reads a 1-byte value from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value read.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int Read1ByteFromScript(int ip, out byte value)
        {
            value = ScriptSpace[ip++];
            return 1;
        }

        /// <summary>
        /// Reads a floating-point value to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <remarks>
        /// NOTE: this really a 16-bit fixed-point value.
        /// </remarks>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        public float ReadFloatFromScript(int ip)
        {
            _ = ReadFloatFromScript(ip, out float value);
            return value;
        }

        /// <summary>
        /// Reads a floating-point value to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <remarks>
        /// NOTE: this really a 16-bit fixed-point value.
        /// </remarks>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value read.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int ReadFloatFromScript(int ip, out float value)
        {
            int ret = Read2BytesFromScript(ip, out short s);
            value = s / 16.0f;
            return ret;
        }

        /// <summary>
        /// Reads a GXT key from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        public string ReadTextLabelFromScript(int ip)
        {
            _ = ReadTextLabelFromScript(ip, out string value);
            return value;
        }

        /// <summary>
        /// Reads a GXT key from the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to read (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value read.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int ReadTextLabelFromScript(int ip, out string value)
        {
            byte[] data = new byte[KeyLengthInScript];
            ScriptSpace.CopyTo(ip, data, 0, KeyLengthInScript);

            value = Encoding.ASCII.GetString(data).TrimFromZero();
            return KeyLengthInScript;
        }

        /// <summary>
        /// Writes a 4-byte value to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to write (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value to write.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int Write4BytesToScript(int ip, int value)
        {
            ScriptSpace[ip++] = (byte) (value & 0xFF);
            ScriptSpace[ip++] = (byte) ((value >> 8) & 0xFF);
            ScriptSpace[ip++] = (byte) ((value >> 16) & 0xFF);
            ScriptSpace[ip++] = (byte) ((value >> 24) & 0xFF);
            return 4;
        }

        /// <summary>
        /// Writes a 2-byte value to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to write (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value to write.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int Write2BytesToScript(int ip, short value)
        {
            ScriptSpace[ip++] = (byte) (value & 0xFF);
            ScriptSpace[ip++] = (byte) ((value >> 8) & 0xFF);
            return 2;
        }

        /// <summary>
        /// Writes a 1-byte value to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to write (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value to write.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int Write1ByteToScript(int ip, byte value)
        {
            ScriptSpace[ip++] = value;
            return 1;
        }

        /// <summary>
        /// Writes a float value to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <remarks>
        /// NOTE: this really a 16-bit fixed-point value.
        /// </remarks>
        /// <param name="ip">
        /// The byte offset of the value to write (instruction pointer).
        /// </param>
        /// <param name="value">
        /// The value to write.
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int WriteFloatToScript(int ip, float value)
        {
            return Write2BytesToScript(ip, (short) (value * 16.0f));
        }

        /// <summary>
        /// Writes a GXT key to the <see cref="ScriptSpace"/>.
        /// </summary>
        /// <param name="ip">
        /// The byte offset of the value to write (instruction pointer).
        /// </param>
        /// <param name="label">
        /// The text value to write. Max length: 8 (NUL-terminated)
        /// </param>
        /// <returns>
        /// The number of bytes read.
        /// </returns>
        public int WriteTextLabelToScript(int ip, string label)
        {
            int len = Math.Min(label.Length, KeyLengthInScript - 1);
            for (int i = 0; i < KeyLengthInScript; i++)
            {
                ScriptSpace[ip++] = (i < len)
                    ? (byte) label[i]
                    : (byte) 0;
            }

            return KeyLengthInScript;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            if (p.IsDE)
            {
                m_scriptInfo = buf.ReadObject<ScriptInfo>();
                // TODO: artificially create this for other script versions
            }

            buf.Mark();
            int size = ReadBlockHeader(buf);

            int varSpace = buf.ReadInt32();
            m_scriptSpace = buf.ReadArray<byte>(varSpace);
            int unusedSize = buf.ReadInt32();
            Debug.Assert(unusedSize == sizeof(int)
                + SizeOf<Contact>(prm) * p.NumContacts
                + SizeOf<Collective>(prm) * p.NumCollectives
                + sizeof(int)
                + SizeOf<BuildingSwap>(prm) * p.NumBuildingSwaps
                + SizeOf<InvisibleObject>(prm) * p.NumInvisibilitySettings
                + 4 * sizeof(int));
            m_onAMissionFlag = buf.ReadInt32();
            m_contacts = buf.ReadArray<Contact>(p.NumContacts);
            m_collectives = buf.ReadArray<Collective>(p.NumCollectives);
            m_nextFreeCollectiveIndex = buf.ReadInt32();
            m_buildingSwapArray = buf.ReadArray<BuildingSwap>(p.NumBuildingSwaps);
            m_invisibilitySettingArray = buf.ReadArray<InvisibleObject>(p.NumInvisibilitySettings);
            m_usingAMultiScriptFile = buf.ReadBool();
            buf.ReadByte();
            buf.ReadUInt16();
            m_mainScriptSize = buf.ReadInt32();
            m_largestMissionScriptSize = buf.ReadInt32();
            m_numberOfMissionScripts = buf.ReadInt16();
            buf.ReadUInt16();
            int runningScripts = buf.ReadInt32();
            m_activeScripts = buf.ReadArray<RunningScript>(runningScripts);

            VerifyBlockSize(buf, size, GetBlockSize(p));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            if (p.IsDE)
            {
                buf.Write(m_scriptInfo);
            }

            int size = GetBlockSize(p);
            int unusedSize = sizeof(int)
                + SizeOf<Contact>(prm) * p.NumContacts
                + SizeOf<Collective>(prm) * p.NumCollectives
                + sizeof(int)
                + SizeOf<BuildingSwap>(prm) * p.NumBuildingSwaps
                + SizeOf<InvisibleObject>(prm) * p.NumInvisibilitySettings
                + 4 * sizeof(int);

            buf.Mark();
            WriteBlockHeader(buf, size - SaveHelper.BlockHeaderSize);

            buf.Write(m_scriptSpace.Count);
            buf.Write(m_scriptSpace);
            buf.Write(unusedSize);
            buf.Write(m_onAMissionFlag);
            buf.Write(m_contacts, p.NumContacts);
            buf.Write(m_collectives, p.NumCollectives);
            buf.Write(m_nextFreeCollectiveIndex);
            buf.Write(m_buildingSwapArray, p.NumBuildingSwaps);
            buf.Write(m_invisibilitySettingArray, p.NumInvisibilitySettings);
            buf.Write(m_usingAMultiScriptFile);
            buf.Write((byte) 0);
            buf.Write((short) 0);
            buf.Write(m_mainScriptSize);
            buf.Write(m_largestMissionScriptSize);
            buf.Write(m_numberOfMissionScripts);
            buf.Write((short) 0);
            buf.Write(m_activeScripts.Count);
            buf.Write(m_activeScripts);
        }

        protected override int GetSize(SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            return (p.IsDE ? SizeOf(m_scriptInfo, prm) : 0) + GetBlockSize(p);
        }

        private int GetBlockSize(SerializationParams prm)
        {
            var p = (GTA3SaveParams) prm;

            return SaveHelper.BlockHeaderSize
                + sizeof(int)
                + m_scriptSpace.Count
                + sizeof(int)
                + sizeof(int)
                + SizeOf<Contact>(prm) * p.NumContacts
                + SizeOf<Collective>(prm) * p.NumCollectives
                + sizeof(int)
                + SizeOf<BuildingSwap>(prm) * p.NumBuildingSwaps
                + SizeOf<InvisibleObject>(prm) * p.NumInvisibilitySettings
                + 5 * sizeof(int)
                + SizeOf<RunningScript>(prm) * m_activeScripts.Count;
        }
    }
}
