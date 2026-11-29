using GTASaveData.Extensions;
using GTASaveData.Helpers;
using GTASaveData.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;

namespace GTASaveData
{
    /// <summary>
    /// A random-access byte buffer with sequential read/write capability.
    /// </summary>
    /// <remarks>
    /// When a read or write operation is performed, the data pointer is incremented
    /// by the number of bytes operated on. The pointer may also be manually set forward
    /// or back arbitrarily within the bounds of the buffer.
    /// </remarks>
    public sealed class DataBuffer : IDisposable
    {
        private static readonly byte[] DefaultPaddingBytes = new byte[1] { 0 };

        private readonly MemoryStream m_buffer;
        private readonly SerializationParams m_params;
        private readonly HashSet<int> m_notSaved;
        private bool m_disposed;

        /// <summary>
        /// Gets or sets a saved position in the buffer.
        /// </summary>
        public int MarkedPosition { get; set; }

        /// <summary>
        /// Gets the current buffer position.
        /// </summary>
        public int Position => (int) m_buffer.Position;

        /// <summary>
        /// Gets the number of bytes spanning from <see cref="MarkedPosition"/> to <see cref="Position"/>.
        /// </summary>
        public int Offset => Position - MarkedPosition;

        /// <summary>
        /// Gets the length of the buffer in bytes.
        /// </summary>
        public int Length => (int) m_buffer.Length;

        /// <summary>
        /// Gets or sets the padding type.
        /// </summary>
        public PaddingScheme PaddingType
        {
            get { return m_params.PaddingType; }
            set { m_params.PaddingType = value; }
        }

        /// <summary>
        /// Gets or sets the pattern used when the padding type is <see cref="PaddingScheme.Pattern"/>.
        /// </summary>
        public byte[] PaddingBytes
        {
            get { return m_params.PaddingBytes; }
            set { m_params.PaddingBytes = value ?? DefaultPaddingBytes; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to read and write data in big-endian byte order.
        /// </summary>
        /// <remarks>
        /// When <c>true</c>, primitives and struct fields are read and written in big-endian byte
        /// order; when <c>false</c>, little-endian order is used. Struct fields are byte-reversed
        /// as necessary to match the requested order.
        /// </remarks>
        public bool BigEndian
        {
            get { return m_params.BigEndian; }
            set { m_params.BigEndian = value; }
        }

        private DataBuffer(MemoryStream buffer, SerializationParams p)
        {
            m_buffer = buffer;
            m_params = p;
            m_notSaved = new HashSet<int>();
        }

        /// <summary>
        /// Creates a new expandable <see cref="DataBuffer"/>.
        /// </summary>
        public DataBuffer()
            : this(new MemoryStream(), new SerializationParams())
        { }

        /// <summary>
        /// Creates a new expandable <see cref="DataBuffer"/> using the specified serialization parameters.
        /// </summary>
        /// <param name="p">The serialization parameters to use.</param>
        public DataBuffer(SerializationParams p)
            : this(new MemoryStream(), p)
        { }

        /// <summary>
        /// Creates a new fixed-size <see cref="DataBuffer"/> with the specified data.
        /// </summary>
        /// <param name="data">The data to contain within the buffer.</param>
        public DataBuffer(byte[] data)
            : this(new MemoryStream(data), new SerializationParams())
        { }

        /// <summary>
        /// Creates a new fixed-size <see cref="DataBuffer"/> with the specified data and serialization parameters.
        /// </summary>
        /// <param name="data">The data to contain within the buffer.</param>
        /// <param name="p">The serialization parameters to use.</param>
        public DataBuffer(byte[] data, SerializationParams p)
            : this(new MemoryStream(data), p)
        { }

        /// <summary>
        /// Creates a new fixed-size <see cref="DataBuffer"/>.
        /// </summary>
        /// <param name="size">The buffer size.</param>
        public DataBuffer(int size)
            : this(new byte[size], new SerializationParams())
        { }

        /// <summary>
        /// Creates a new fixed-size <see cref="DataBuffer"/> using the specified serialization parameters.
        /// </summary>
        /// <param name="size">The buffer size.</param>
        /// <param name="p">The serialization parameters to use.</param>
        public DataBuffer(int size, SerializationParams p)
            : this(new byte[size], p)
        { }

        /// <summary>
        /// Reads a generic value.
        /// </summary>
        /// <typeparam name="T">The type of data to read.</typeparam>
        /// <param name="obj">
        /// An object of type <typeparamref name="T"/> extracted from the
        /// buffer.
        /// </param>
        /// <param name="length">
        /// The number of bytes/characters to read if <paramref name="obj"/> is a
        /// <see cref="byte"/> array, <see cref="bool"/>, or <see cref="string"/>.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to read 16-bit characters if
        /// <typeparamref name="T"/> is a <see cref="char"/> or <see cref="string"/>.
        /// </param>
        /// <returns>The number of bytes read.</returns>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="NotSupportedException">
        /// Thrown if <typeparamref name="T"/> is not one of the following:
        /// <see cref="byte"/>[],
        /// <see cref="byte"/>,
        /// <see cref="sbyte"/>,
        /// <see cref="bool"/>,
        /// <see cref="char"/>,
        /// <see cref="double"/>,
        /// <see cref="float"/>,
        /// <see cref="int"/>,
        /// <see cref="long"/>,
        /// <see cref="short"/>,
        /// <see cref="uint"/>,
        /// <see cref="ulong"/>,
        /// <see cref="ushort"/>,
        /// <see cref="string"/>,
        /// <see cref="ISaveDataObject"/>.
        /// </exception>
        internal int GenericRead<T>(out T obj, int length = 0, bool unicode = false)
        {
            Type t = typeof(T);
            if (t.IsEnum) t = Enum.GetUnderlyingType(t);

            object o = null;
            int mark = Position;

            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));

            if (t == typeof(byte[])) o = ReadBytes(length);
            else if (t == typeof(byte)) o = ReadByte();
            else if (t == typeof(sbyte)) o = ReadSByte();
            else if (t == typeof(bool)) o = ReadBool((length == 0) ? 1 : length);
            else if (t == typeof(char)) o = ReadChar(unicode);
            else if (t == typeof(double)) o = ReadDouble();
            else if (t == typeof(float)) o = ReadFloat();
            else if (t == typeof(int)) o = ReadInt32();
            else if (t == typeof(uint)) o = ReadUInt32();
            else if (t == typeof(long)) o = ReadInt64();
            else if (t == typeof(ulong)) o = ReadUInt64();
            else if (t == typeof(short)) o = ReadInt16();
            else if (t == typeof(ushort)) o = ReadUInt16();
            else if (t == typeof(string)) o = (length == 0) ? ReadString(unicode) : ReadChars(length, unicode);
            else if (t.Implements(typeof(ISaveDataObject)))
            {
                var tp = new Type[] { typeof(SerializationParams) };
                var m = GetType().GetMethods().Single(mi => mi.Name == nameof(ReadObject) && mi.GetParameters().Count() == 0).MakeGenericMethod(t);
                try
                {
                    o = m.Invoke(this, new object[] { });
                }
                catch (TargetInvocationException ex)
                {
                    ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                }
            }
            else if (t.IsValueType)
            {
                var m = GetType().GetMethod(nameof(ReadStruct)).MakeGenericMethod(t);
                o = m.Invoke(this, null);
            }
            else throw SerializationNotSupported(typeof(T));

            obj = (T) o;
            return Position - mark;
        }

        /// <summary>
        /// Reads a block of bytes.
        /// </summary>
        /// <param name="buffer">The output buffer.</param>
        /// <param name="index">The index in the output buffer at which to begin storing bytes.</param>
        /// <param name="count">The number of bytes to read.</param>
        /// <returns>The actual number of bytes read, or -1 if the end of the stream has been reached.</returns>
        public int Read(byte[] buffer, int index, int count)
        {
            return m_buffer.Read(buffer, index, count);
        }

        /// <summary>
        /// Reads a byte array.
        /// </summary>
        /// <param name="count">The number of bytes to read.</param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public byte[] ReadBytes(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            byte[] data = new byte[count];
            int bytesRead = Read(data, 0, count);
            if (bytesRead < count)
            {
                throw EndOfStream();
            }

            return data;
        }

        /// <summary>
        /// Reads an unsigned 8-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public byte ReadByte()
        {
            int b = m_buffer.ReadByte();
            if (b == -1)
            {
                throw EndOfStream();
            }

            return (byte) b;
        }

        /// <summary>
        /// Reads a signed 8-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public sbyte ReadSByte()
        {
            int b = m_buffer.ReadByte();
            if (b == -1)
            {
                throw EndOfStream();
            }

            return (sbyte) b;
        }

        /// <summary>
        /// Reads a true/false value.
        /// </summary>
        /// <remarks>
        /// A stream of zeros is considered false.
        /// </remarks>
        /// <param name="byteCount">The number of bytes to read and treat as true/false.</param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public bool ReadBool(int byteCount = 1)
        {
            if (byteCount < 1) throw new ArgumentOutOfRangeException(nameof(byteCount));

            byte[] buffer = ReadBytes(byteCount);
            byte value = 0;

            foreach (byte b in buffer)
            {
                value |= b;
            }

            return value != 0;
        }

        /// <summary>
        /// Reads an 8- or 16-bit character.
        /// </summary>
        /// <param name="unicode">A value indicating whether to read 16-bit characters.</param>
        /// <exception cref="EndOfStreamException"/>
        public char ReadChar(bool unicode = false)
        {
            return (unicode)
                ? (char) ReadUInt16()
                : (char) ReadByte();
        }

        /// <summary>
        /// Reads a 32-bit IEEE-754 float value.
        /// </summary>
        /// <returns>A float value.</returns>
        /// <exception cref="EndOfStreamException"/>
        public float ReadFloat()
        {
            byte[] data = ReadBytes(sizeof(float));
            if (BigEndian)
            {
                data = data.Reverse().ToArray();
            }

            return BitConverter.ToSingle(data, 0);
        }

        /// <summary>
        /// Reads a 64-bit IEEE-754 float value.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public double ReadDouble()
        {
            byte[] data = ReadBytes(sizeof(double));
            if (BigEndian)
            {
                data = data.Reverse().ToArray();
            }

            return BitConverter.ToDouble(data, 0);
        }

        /// <summary>
        /// Reads a signed 16-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public short ReadInt16()
        {
            return (short) ReadUInt16();
        }

        /// <summary>
        /// Reads a signed 32-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public int ReadInt32()
        {
            return (int) ReadUInt32();
        }

        /// <summary>
        /// Reads a signed 64-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public long ReadInt64()
        {
            return (long) ReadUInt64();
        }

        /// <summary>
        /// Reads an unsigned 16-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public ushort ReadUInt16()
        {
            byte[] data = ReadBytes(sizeof(ushort));
            return (BigEndian)
                ? (ushort) ((data[0] << 8) | data[1])
                : (ushort) ((data[1] << 8) | data[0]);
        }

        /// <summary>
        /// Reads an unsigned 32-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public uint ReadUInt32()
        {
            byte[] data = ReadBytes(sizeof(uint));
            return (BigEndian)
                ? (uint) ((data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3])
                : (uint) ((data[3] << 24) | (data[2] << 16) | (data[1] << 8) | data[0]);
        }

        /// <summary>
        /// Reads an unsigned 64-bit integer.
        /// </summary>
        /// <exception cref="EndOfStreamException"/>
        public ulong ReadUInt64()
        {
            ulong[] data = ReadBytes(sizeof(ulong)).Select(x => (ulong) x).ToArray();
            return (BigEndian)
                ? ((data[0] << 56) | (data[1] << 48) | (data[2] << 40) | (data[3] << 32) | (data[4] << 24) | (data[5] << 16) | (data[6] << 8) | data[7])
                : ((data[7] << 56) | (data[6] << 48) | (data[5] << 40) | (data[4] << 32) | (data[3] << 24) | (data[2] << 16) | (data[1] << 8) | data[0]);
        }

        /// <summary>
        /// Reads a zero-terminated string.
        /// </summary>
        /// <param name="unicode">A value indicating whether to read 16-bit characters.</param>
        /// <exception cref="EndOfStreamException"/>
        public string ReadString(bool unicode = false)
        {
            string s = "";
            char c;

            while ((c = ReadChar(unicode)) != '\0')
            {
                s += c;
            }

            return s;
        }

        /// <summary>
        /// Reads a fixed-length string.
        /// </summary>
        /// <remarks>
        /// The number of bytes necessary for <paramref name="length"/> characters
        /// will be read. If a zero is found, the resulting string will be truncated at that point.
        /// </remarks>
        /// <param name="unicode">A value indicating whether to read 16-bit characters.</param>
        /// <param name="length">The number of characters to read.</param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public string ReadChars(int length, bool unicode = false)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            if (length == 0) return ReadString(unicode);

            string s = "";
            bool foundNull = false;

            for (int i = 0; i < length; i++)
            {
                char c = ReadChar(unicode);
                if (c == '\0')
                {
                    foundNull = true;
                }

                if (!foundNull)
                {
                    s += c;
                }
            }

            return s;
        }

        private void CorrectEndianness(Type type, byte[] data, int offset = 0)
        {
            if ((BitConverter.IsLittleEndian && !m_params.BigEndian) ||
                (!BitConverter.IsLittleEndian && m_params.BigEndian))
            {
                return;
            }

            if (type.IsPrimitive)
            {
                Array.Reverse(data);
                return;
            }

            foreach (var field in type.GetFields())
            {
                var fieldType = field.FieldType;
                if (fieldType == typeof(string) ||
                    fieldType == typeof(char[]) ||
                    fieldType == typeof(byte[]) ||
                    field.IsStatic)
                {
                    continue;
                }

                if (fieldType.IsEnum)
                {
                    fieldType = fieldType.GetEnumUnderlyingType();
                }

                int fieldOffset = Marshal.OffsetOf(type, field.Name).ToInt32();
                int fieldSize = Marshal.SizeOf(fieldType);
                int effectiveOffset = offset + fieldOffset;

                var subFields = fieldType.GetFields().Where(x => x.IsStatic == false).ToArray();
                if (subFields.Length == 0)
                {
                    Array.Reverse(data, effectiveOffset, fieldSize);
                }
                else
                {
                    CorrectEndianness(fieldType, data, effectiveOffset);
                }
            }
        }

        /// <summary>
        /// Reads a structure.
        /// </summary>
        /// <typeparam name="T">The type of struct to read.</typeparam>
        /// <exception cref="EndOfStreamException"/>
        public T ReadStruct<T>() where T : struct
        {
            Type type = typeof(T);
            if (type.IsEnum)
                type = type.GetEnumUnderlyingType();

            int size = Marshal.SizeOf(type);
            var data = new byte[size];

            int bytesRead = Read(data, 0, size);
            Debug.Assert(bytesRead == size);

            CorrectEndianness(type, data);

            var pObj = Marshal.AllocHGlobal(size);
            Marshal.Copy(data, 0, pObj, Math.Min(bytesRead, size));
            T struc = (T) Marshal.PtrToStructure(pObj, type);
            Marshal.FreeHGlobal(pObj);

            return struc;
        }

        /// <summary>
        /// Reads an <see cref="ISaveDataObject"/>.
        /// </summary>
        /// <typeparam name="T">The type of <see cref="ISaveDataObject"/> to read.</typeparam>
        /// <exception cref="EndOfStreamException"/>
        public T ReadObject<T>() where T : ISaveDataObject, new()
        {
            T obj = new T();
            obj.ReadData(this, m_params);

            return obj;
        }

        /// <summary>
        /// Reads an <see cref="ISaveDataObject"/>.
        /// </summary>
        /// <typeparam name="T">The type of <see cref="ISaveDataObject"/> to read.</typeparam>
        /// <param name="obj">the object to populate.</param>
        /// <exception cref="EndOfStreamException"/>
        public int ReadObject<T>(T obj) where T : ISaveDataObject
        {
            return obj.ReadData(this, m_params);
        }


        /// <summary>
        /// Reads an array of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The array element type.</typeparam>
        /// <param name="count">The number of elements to read.</param>
        /// <param name="itemLength">
        /// The number of bytes/characters to read per element if <typeparamref name="T"/> is
        /// <see cref="byte"/>[], <see cref="bool"/>, or <see cref="string"/>.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to read 16-bit characters if
        /// <typeparamref name="T"/> is a <see cref="char"/> or <see cref="string"/>.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public T[] ReadArray<T>(int count, int itemLength = 0, bool unicode = false)
        {
            List<T> items = new List<T>();
            for (int i = 0; i < count; i++)
            {
                GenericRead(out T obj, itemLength, unicode);
                items.Add(obj);
            }

            return items.ToArray();
        }

        /// <summary>
        /// Writes a generic value.
        /// </summary>
        /// <typeparam name="T">The type of data to write.</typeparam>
        /// <param name="value">The <typeparamref name="T"/> value to write.</param>
        /// <param name="length">
        /// The number of bytes/characters to write if <paramref name="value"/> is a
        /// <see cref="byte"/>[], <see cref="bool"/> or <see cref="string"/>.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to write 16-bit characters if
        /// <typeparamref name="T"/> is a <see cref="char"/> or <see cref="string"/>.
        /// </param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="NotSupportedException">
        /// Thrown if <typeparamref name="T"/> is not one of the following:
        /// <see cref="byte"/>[],
        /// <see cref="byte"/>,
        /// <see cref="sbyte"/>,
        /// <see cref="bool"/>,
        /// <see cref="char"/>,
        /// <see cref="double"/>,
        /// <see cref="float"/>,
        /// <see cref="int"/>,
        /// <see cref="long"/>,
        /// <see cref="short"/>,
        /// <see cref="uint"/>,
        /// <see cref="ulong"/>,
        /// <see cref="ushort"/>,
        /// <see cref="string"/>,
        /// <see cref="ISaveDataObject"/>.
        /// </exception>
        internal int GenericWrite<T>(T value, int length = 0, bool unicode = false)
        {
            Type t = typeof(T);
            if (t.IsEnum) t = Enum.GetUnderlyingType(t);

            if (value == null) throw new ArgumentNullException(nameof(value));
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));

            byte[] b = value as byte[];
            if (t == typeof(byte[])) return Write(b, 0, (length == 0) ? b.Length : length);
            else if (t == typeof(byte)) return Write(Convert.ToByte(value));
            else if (t == typeof(sbyte)) return Write(Convert.ToSByte(value));
            else if (t == typeof(bool)) return Write(Convert.ToBoolean(value), (length == 0) ? 1 : length);
            else if (t == typeof(char)) return Write(Convert.ToChar(value), unicode);
            else if (t == typeof(double)) return Write(Convert.ToDouble(value));
            else if (t == typeof(float)) return Write(Convert.ToSingle(value));
            else if (t == typeof(int)) return Write(Convert.ToInt32(value));
            else if (t == typeof(uint)) return Write(Convert.ToUInt32(value));
            else if (t == typeof(long)) return Write(Convert.ToInt64(value));
            else if (t == typeof(ulong)) return Write(Convert.ToUInt64(value));
            else if (t == typeof(short)) return Write(Convert.ToInt16(value));
            else if (t == typeof(ushort)) return Write(Convert.ToUInt16(value));
            else if (t == typeof(string)) return (length == 0) ? WriteString((string)(object) value, unicode) : WriteChars((string)(object) value, length, unicode);
            else if (t.Implements(typeof(ISaveDataObject))) return Write((ISaveDataObject) value);
            else if (t.IsValueType) return Write(t, value);
            else throw SerializationNotSupported(typeof(T));
        }

        /// <summary>
        /// Writes a block of bytes.
        /// </summary>
        /// <param name="buffer">The input buffer containing data to write.</param>
        /// <param name="index">The starting index in the input buffer.</param>
        /// <param name="count">The number of bytes to write.</param>
        /// <returns>The actual number of bytes written, or -1 if the end of the stream has been reached.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(byte[] buffer, int index, int count)
        {
            try
            {
                m_buffer.Write(buffer, index, count);
                return count;
            }
            catch (NotSupportedException)   // "Memory stream is not expandable."
            {
                return -1;
            }
        }

        /// <summary>
        /// Writes a byte array.
        /// </summary>
        /// <param name="data">The bytes to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(byte[] data)
        {
            int bytesWritten = Write(data, 0, data.Length);
            if (bytesWritten < data.Length)
            {
                throw EndOfStream();
            }

            return bytesWritten;
        }

        /// <summary>
        /// Writes an unsigned 8-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(byte value)
        {
            try
            {
                m_buffer.WriteByte(value);
                return sizeof(byte);
            }
            catch (NotSupportedException)   // "Memory stream is not expandable."
            {
                throw EndOfStream();
            }
        }

        /// <summary>
        /// Writes a signed 8-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(sbyte value)
        {
            try
            {
                m_buffer.WriteByte((byte) value);
                return sizeof(sbyte);
            }
            catch (NotSupportedException)   // "Memory stream is not expandable."
            {
                throw EndOfStream();
            }
        }

        /// <summary>
        /// Writes a true/false value.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(bool value)
        {
            return Write(value, 1);
        }

        /// <summary>
        /// Writes a true/false value.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <param name="byteCount">The number of bytes to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public int Write(bool value, int byteCount)
        {
            if (byteCount < 1) throw new ArgumentOutOfRangeException(nameof(byteCount));

            byte[] data = new byte[byteCount];
            int index = (BigEndian) ? byteCount - 1 : 0;
            data[index] = (value) ? (byte) 1 : (byte) 0;

            return Write(data);
        }

        /// <summary>
        /// Writes an 8-bit character.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(char value)
        {
           return Write(value, false);
        }

        /// <summary>
        /// Writes an 8- or 16-bit character.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <param name="unicode">A value indicating whether to write 16-bit characters.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(char value, bool unicode)
        {
            return (unicode)
                ? Write((ushort) value)
                : Write((byte) value);
        }

        /// <summary>
        /// Writes a 32-bit IEEE-754 float value.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(float value)
        {
            byte[] data = BitConverter.GetBytes(value);
            if (BigEndian)
            {
                data = data.Reverse().ToArray();
            }

            return Write(data);
        }

        /// <summary>
        /// Writes a 64-bit IEEE-754 float value.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(double value)
        {
            byte[] data = BitConverter.GetBytes(value);
            if (BigEndian)
            {
                data = data.Reverse().ToArray();
            }

            return Write(data);
        }

        /// <summary>
        /// Writes a signed 16-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(short value)
        {
            return Write((ushort) value);
        }

        /// <summary>
        /// Writes a signed 32-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(int value)
        {
            return Write((uint) value);
        }

        /// <summary>
        /// Writes a signed 64-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(long value)
        {
            return Write((ulong) value);
        }

        /// <summary>
        /// Writes an unsigned 16-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(ushort value)
        {
            byte[] data = new byte[sizeof(ushort)];
            if (BigEndian)
            {
                data[0] = (byte) ((value & 0xFF00) >> 8);
                data[1] = (byte) ((value & 0x00FF));
            }
            else
            {
                data[0] = (byte) ((value & 0x00FF));
                data[1] = (byte) ((value & 0xFF00) >> 8);
            }

            return Write(data);
        }

        /// <summary>
        /// Writes an unsigned 32-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(uint value)
        {
            byte[] data = new byte[sizeof(uint)];
            if (BigEndian)
            {
                data[0] = (byte) ((value & 0xFF000000) >> 24);
                data[1] = (byte) ((value & 0x00FF0000) >> 16);
                data[2] = (byte) ((value & 0x0000FF00) >> 8);
                data[3] = (byte) ((value & 0x000000FF));
            }
            else
            {
                data[0] = (byte) ((value & 0x000000FF));
                data[1] = (byte) ((value & 0x0000FF00) >> 8);
                data[2] = (byte) ((value & 0x00FF0000) >> 16);
                data[3] = (byte) ((value & 0xFF000000) >> 24);
            }

            return Write(data);
        }

        /// <summary>
        /// Writes an unsigned 64-bit integer.
        /// </summary>
        /// <param name="value">The value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write(ulong value)
        {
            byte[] data = new byte[sizeof(ulong)];
            if (BigEndian)
            {
                data[0] = (byte) ((value & 0xFF00000000000000) >> 56);
                data[1] = (byte) ((value & 0x00FF000000000000) >> 48);
                data[2] = (byte) ((value & 0x0000FF0000000000) >> 40);
                data[3] = (byte) ((value & 0x000000FF00000000) >> 32);
                data[4] = (byte) ((value & 0x00000000FF000000) >> 24);
                data[5] = (byte) ((value & 0x0000000000FF0000) >> 16);
                data[6] = (byte) ((value & 0x000000000000FF00) >> 8);
                data[7] = (byte) ((value & 0x00000000000000FF));
            }
            else
            {
                data[0] = (byte) ((value & 0x00000000000000FF));
                data[1] = (byte) ((value & 0x000000000000FF00) >> 8);
                data[2] = (byte) ((value & 0x0000000000FF0000) >> 16);
                data[3] = (byte) ((value & 0x00000000FF000000) >> 24);
                data[4] = (byte) ((value & 0x000000FF00000000) >> 32);
                data[5] = (byte) ((value & 0x0000FF0000000000) >> 40);
                data[6] = (byte) ((value & 0x00FF000000000000) >> 48);
                data[7] = (byte) ((value & 0xFF00000000000000) >> 56);
            }

            return Write(data);
        }

        /// <summary>
        /// Writes a null-terminated string.
        /// </summary>
        /// <param name="value">
        /// The string value to write.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to write 16-bit characters.
        /// </param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="EndOfStreamException"/>
        public int WriteString(string value, bool unicode = false)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));

            Encoding encoding = (unicode)
                ? (BigEndian) ? Encoding.BigEndianUnicode : Encoding.Unicode
                : Encoding.ASCII;

            return Write(encoding.GetBytes(value + '\0'));
        }

        /// <summary>
        /// Writes a fixed-length string, null-terminating it within the buffer.
        /// </summary>
        /// <remarks>
        /// If <paramref name="value"/> exceeds <paramref name="length"/>, it will be truncated
        /// and a zero written as its final character so as not to exceed <paramref name="length"/>.
        /// If it is shorter, zeros will be written until <paramref name="length"/> is reached.
        /// A <paramref name="length"/> of zero writes the entire string as a null-terminated string.
        /// </remarks>
        /// <param name="value">
        /// The string value to write.
        /// </param>
        /// <param name="length">
        /// The number of characters to write.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to write 16-bit characters.
        /// </param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public int WriteChars(string value, int length, bool unicode = false)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            if (length == 0) return WriteString(value, unicode);

            Encoding encoding = (unicode)
                ? (BigEndian) ? Encoding.BigEndianUnicode : Encoding.Unicode
                : Encoding.ASCII;

            value = (value.Length >= length)
                ? value.Substring(0, length - 1) + '\0'
                : value + '\0';

            int numPadding = (length - value.Length);
            if (unicode)
            {
                numPadding *= 2;
            }

            int bytesWritten = Write(encoding.GetBytes(value));
            Skip(numPadding);

            return bytesWritten + numPadding;
        }

        /// <summary>
        /// Writes a fixed-length string without inserting a null terminator.
        /// </summary>
        /// <remarks>
        /// If <paramref name="value"/> exceeds <paramref name="length"/>, it will be truncated;
        /// otherwise zeros will be written until <paramref name="length"/> is reached. No null
        /// terminator is ever inserted, making this suitable for fixed-width identifiers such as
        /// block tags.
        /// </remarks>
        /// <param name="value">
        /// The string value to write.
        /// </param>
        /// <param name="length">
        /// The number of characters to write.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to write 16-bit characters.
        /// </param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public int WriteFixed(string value, int length, bool unicode = false)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));

            Encoding encoding = (unicode)
                ? (BigEndian) ? Encoding.BigEndianUnicode : Encoding.Unicode
                : Encoding.ASCII;

            value = (value.Length >= length)
                ? value.Substring(0, length)
                : value + '\0';

            int numPadding = (length - value.Length);
            if (unicode)
            {
                numPadding *= 2;
            }

            int bytesWritten = Write(encoding.GetBytes(value));
            Skip(numPadding);

            return bytesWritten + numPadding;
        }

        /// <summary>
        /// Writes a structure.
        /// </summary>
        /// <typeparam name="T">The type of struct to write.</typeparam>
        /// <param name="value">The struct value to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="EndOfStreamException"/>
        public int Write<T>(T value) where T : struct
        {
            return Write(typeof(T), value);
        }

        private int Write(Type type, object obj)
        {
            if (type.IsEnum)
                type = type.GetEnumUnderlyingType();

            int size = Marshal.SizeOf(type);
            var data = new byte[size];

            var pObj = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(obj, pObj, false);
            Marshal.Copy(pObj, data, 0, size);
            Marshal.FreeHGlobal(pObj);

            CorrectEndianness(type, data);
            return Write(data, 0, size);
        }

        /// <summary>
        /// Writes an <see cref="ISaveDataObject"/> using the specified data format.
        /// </summary>
        /// <param name="value">The object to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="EndOfStreamException"/>
        public int Write(ISaveDataObject value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            return value.WriteData(this, m_params);
        }

        /// <summary>
        /// Writes an array of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The array element type.</typeparam>
        /// <param name="items">The elements to write.</param>
        /// <param name="count">The number of elements to write. If this value is null, the entire array will be written.</param>
        /// <param name="itemLength">
        /// The number of bytes/characters to write per element if <typeparamref name="T"/> is
        /// <see cref="byte"/>[], <see cref="bool"/>, or <see cref="string"/>.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to read 16-bit characters if
        /// <typeparamref name="T"/> is a <see cref="char"/> or <see cref="string"/>.
        /// </param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public int Write<T>(T[] items,
            int? count = null,
            int itemLength = 0,
            bool unicode = false)
            where T : new()
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            int capacity = items.Length;
            int bytesWritten = 0;

            for (int i = 0; i < (count ?? capacity); i++)
            {
                bytesWritten += (i < capacity)
                    ? GenericWrite(items.ElementAt(i), itemLength, unicode)
                    : GenericWrite(new T(), itemLength, unicode);
            }

            return bytesWritten;
        }

        /// <summary>
        /// Writes an array of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The array element type.</typeparam>
        /// <param name="items">The elements to write.</param>
        /// <param name="count">The number of elements to write. If this value is null, the entire array will be written.</param>
        /// <param name="itemLength">
        /// The number of bytes/characters to write per element if <typeparamref name="T"/> is
        /// <see cref="byte"/>[], <see cref="bool"/>, or <see cref="string"/>.
        /// </param>
        /// <param name="unicode">
        /// A value indicating whether to read 16-bit characters if
        /// <typeparamref name="T"/> is a <see cref="char"/> or <see cref="string"/>.
        /// </param>
        /// <returns>The number of bytes written.</returns>
        /// <exception cref="ArgumentNullException"/>
        /// <exception cref="ArgumentOutOfRangeException"/>
        /// <exception cref="EndOfStreamException"/>
        public int Write<T>(ObservableArray<T> items,
            int? count = null,
            int itemLength = 0,
            bool unicode = false)
            where T : new()
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            return Write(items.ToArray(), count, itemLength, unicode);
        }

        /// <summary>
        /// Dispose of this object.
        /// </summary>
        public void Dispose()
        {
            if (!m_disposed)
            {
                m_buffer.Dispose();
                m_disposed = true;
            }
        }

        /// <summary>
        /// Rounds an address up to the next multiple of the specified size.
        /// </summary>
        /// <param name="addr">The address to align.</param>
        /// <param name="size">The byte boundary to align to. Must be a power of 2.</param>
        /// <returns>The aligned address.</returns>
        /// <exception cref="ArgumentException"/>
        public static int Align(int addr, int size = 4)
        {
            if (((size - 1) & size) != 0)
            {
                throw new ArgumentException(Strings.Error_Argument_PowerOfTwo, nameof(size));
            }

            return (addr + size - 1) & ~(size - 1);
        }

        /// <summary>
        /// Rounds an address up to the next multiple of 4.
        /// </summary>
        /// <param name="addr">The address to align.</param>
        /// <returns>The aligned address.</returns>
        public static int Align4(int addr)
        {
            return Align(addr, 4);
        }

        /// <summary>
        /// Advances the cursor to the next 4-byte boundary and fills any skipped bytes with zeros.
        /// </summary>
        public void Align4()
        {
            Write(new byte[Align4(Offset) - Offset]);
        }

        /// <summary>
        /// Advances the cursor to the next boundary of the specified size and fills any skipped bytes with zeros.
        /// </summary>
        /// <param name="size">The byte boundary to align to. Must be a power of 2.</param>
        public void Align(int size)
        {
            Write(new byte[Align(Offset, size) - Offset]);
        }

        /// <summary>
        /// Sets the cursor and mark to 0.
        /// </summary>
        public void Reset()
        {
            Seek(0);
            Mark();
        }

        /// <summary>
        /// Sets <see cref="MarkedPosition"/> to the current cursor position.
        /// </summary>
        /// <returns>The marked position.</returns>
        public int Mark()
        {
            int oldMark = MarkedPosition;
            MarkedPosition = Position;
            return oldMark;
        }

        /// <summary>
        /// Sets the cursor to the specified position in the buffer.
        /// </summary>
        /// <param name="pos">The new position in the buffer.</param>
        public void Seek(int pos)
        {
            m_buffer.Position = pos;
        }

        /// <summary>
        /// Advances the cursor ahead or behind the specified number of bytes.
        /// </summary>
        /// <param name="count">The number of bytes to skip</param>
        public int Skip(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            if (m_buffer.Position + count > m_buffer.Length)
            {
                MarkNotSaved(count);
                return Write(new byte[count]);
            }

            m_buffer.Position += count;
            return (int) m_buffer.Position;
        }

        /// <summary>
        /// Marks a number of the next bytes as not saved, indicating that their values are not
        /// deterministic and cannot be reproduced byte-for-byte.
        /// </summary>
        /// <param name="count">The number of bytes to mark as volatile.</param>
        public void MarkNotSaved(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            int start = Position;
            for (int i = 0; i < count; i++)
            {
                m_notSaved.Add(start + i);
            }
        }

        /// <summary>
        /// Marks a range of bytes as not saved based on an existing mask, offset into the
        /// buffer. Positions where <paramref name="mask"/> is <c>true</c> are marked not saved.
        /// </summary>
        /// <param name="offset">The buffer position corresponding to index 0 of <paramref name="mask"/>.</param>
        /// <param name="mask">A boolean array indicating which bytes are volatile.</param>
        public void MarkNotSaved(int offset, bool[] mask)
        {
            if (mask == null) throw new ArgumentNullException(nameof(mask));

            for (int i = 0; i < mask.Length; i++)
            {
                if (mask[i])
                {
                    m_notSaved.Add(offset + i);
                }
            }
        }

        /// <summary>
        /// Gets a boolean array the same length as the buffer, where each element
        /// indicates whether the corresponding byte is not saved.
        /// </summary>
        public bool[] GetNotSavedMask()
        {
            bool[] mask = new bool[Length];
            foreach (int i in m_notSaved)
            {
                if (i >= 0 && i < mask.Length)
                {
                    mask[i] = true;
                }
            }

            return mask;
        }

        /// <summary>
        /// Writes padding bytes to the buffer based on the current
        /// <see cref="PaddingType"/>.
        /// </summary>
        /// <param name="count">The number of bytes to write.</param>
        public int Pad(int count)
        {
            switch (PaddingType)
            {
                case PaddingScheme.Skip:
                {
                    return Skip(count);
                }

                case PaddingScheme.Zero:
                {
                    return Write(new byte[count]);
                }

                case PaddingScheme.Pattern:
                {
                    byte[] pad = new byte[count];
                    byte[] seq = PaddingBytes;
                    for (int i = 0; i < count; i++)
                    {
                        pad[i] = seq[i % seq.Length];
                    }

                    return Write(pad);
                }

                case PaddingScheme.Random:
                {
                    byte[] pad = new byte[count];
                    Random rand = new Random();
                    rand.NextBytes(pad);

                    return Write(pad);
                }
            }

            throw new InvalidOperationException(Strings.Error_InvalidOperation_Generic);
        }

        /// <summary>
        /// Gets a copy of the data in the buffer from the start up to the current cursor position.
        /// </summary>
        public byte[] GetBytes()
        {
            return GetBuffer().Take(Position).ToArray();
        }

        /// <summary>
        /// Gets a copy of the data in the buffer from the marked position up to the current cursor position.
        /// </summary>
        public byte[] GetBytesFromMark()
        {
            return GetBuffer().Skip(MarkedPosition).Take(Position).ToArray();
        }

        /// <summary>
        /// Gets a copy of all data in the buffer.
        /// </summary>
        public byte[] GetBuffer()
        {
            return m_buffer.ToArray();
        }

        private static NotSupportedException SerializationNotSupported(Type t)
        {
            return new NotSupportedException(string.Format(Strings.Error_Serialization_NotAllowed, t.Name));
        }

        private static EndOfStreamException EndOfStream()
        {
            return new EndOfStreamException(Strings.Error_EndOfStream);
        }

        private static EndOfStreamException EndOfStream(Exception innerException)
        {
            return new EndOfStreamException(Strings.Error_EndOfStream, innerException);
        }
    }

    /// <summary>
    /// Padding schemes are used to control the values written for data structure and buffer padding.
    /// </summary>
    public enum PaddingScheme
    {
        /// <summary>
        /// Skips over the number of bytes neccessary for padding, preserving the existing data.
        /// Behaves like a recycled C array.
        /// </summary>
        Skip,

        /// <summary>
        /// Zeros will be used as padding.
        /// </summary>
        Zero,

        /// <summary>
        /// A specific pattern will be used as padding.
        /// </summary>
        Pattern,

        /// <summary>
        /// Random bytes will be used as padding.
        /// </summary>
        Random,
    };
}
