using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace GTASaveData
{
    /// <summary>
    /// A <see cref="SaveFile{T,P}"/> generalizing the structure shared by
    /// <i>Grand Theft Auto: Liberty City Stories</i> and
    /// <i>Grand Theft Auto: Vice City Stories</i>.
    /// </summary>
    public abstract class SaveFileLCSVCS<TSelf, P> : SaveFile<TSelf, P>
        where TSelf : SaveFileLCSVCS<TSelf, P>, new()
        where P : SerializationParams, ISaveFileParams<P>, new()
    {
        /// <summary>
        /// The running checksum accumulated while reading and writing blocks.
        /// </summary>
        protected int CheckSum { get; set; }

        protected SaveFileLCSVCS(Game game) : base(game) { }

        /// <summary>
        /// Reads a block from <paramref name="file"/>, validating its tag and size.
        /// </summary>
        /// <typeparam name="T">The type of object contained in the block.</typeparam>
        /// <param name="file">The buffer to read from.</param>
        /// <param name="tag">The 4-character tag expected at the start of the block.</param>
        /// <param name="obj">The object read from the block.</param>
        /// <returns>The total size of the block, including its tag, size prefix and alignment.</returns>
        protected int ReadDataBlock<T>(DataBuffer file, string tag, out T obj)
            where T : SaveDataObject, new()
        {
            int oldMark = file.Mark();

            string savedTag = file.ReadChars(4);
            if (savedTag != tag)
                throw new InvalidDataException(string.Format(Strings.Error_InvalidData_InvalidBlockTag, tag, savedTag));

            int size = file.ReadInt32();
            if (file.Position + size > file.Length)
                throw new EndOfStreamException(Strings.Error_InvalidData_UnexpectedEndOfFile);

            if (typeof(BufferedObject).IsAssignableFrom(typeof(T)))
            {
                obj = (T) Activator.CreateInstance(typeof(T), size);
            }
            else
            {
                obj = new T();
            }

            file.ReadObject(obj);
            file.Align4();

            int totalSize = file.Offset;
            file.MarkedPosition = oldMark;

            return totalSize;
        }

        /// <summary>
        /// Writes a block to <paramref name="file"/>, accumulating the checksum.
        /// </summary>
        /// <typeparam name="T">The type of object contained in the block.</typeparam>
        /// <param name="file">The buffer to write to.</param>
        /// <param name="tag">The 4-character tag to write at the start of the block.</param>
        /// <param name="obj">The object to write into the block.</param>
        /// <returns>The total size of the block, including its tag, size prefix and alignment.</returns>
        protected int WriteDataBlock<T>(DataBuffer file, string tag, T obj)
            where T : SaveDataObject
        {
            int size = Serializer.Write(obj, Params, out byte[] data, out bool[] indeterminateMask);
            int sizeAligned = Align4(size);

            int oldMark = file.Mark();
            int dataOffset = file.Position + 8;

            file.Write(tag, length: 4, zeroTerminate: false);
            file.Write(size);
            file.Write(data);
            file.MarkNotSaved(dataOffset, indeterminateMask);

            file.Align4();
            int totalSize = file.Offset;

            Debug.Assert(totalSize == sizeAligned + 8);
            CheckSum += file.GetBytesFromMark().Sum(x => x);

            file.MarkedPosition = oldMark;
            return totalSize;
        }
    }
}
