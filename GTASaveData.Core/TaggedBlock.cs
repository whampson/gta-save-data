using GTASaveData.Helpers;

namespace GTASaveData
{
    /// <summary>
    /// Base class for save-data blocks that are prefixed by a 4-character tag
    /// and a 4-byte size field. Validates the block tag and size by throwing a
    /// <see cref="SerializationException"/>.
    /// </summary>
    /// <typeparam name="TSelf">The block type.</typeparam>
    public abstract class TaggedBlock<TSelf> : SaveDataObject
        where TSelf : TaggedBlock<TSelf>, new()
    {
        /// <summary>
        /// The 4-character tag that identifies this block.
        /// </summary>
        protected abstract string BlockTag { get; }

        /// <summary>
        /// Reads the block header and validates its tag.
        /// </summary>
        /// <param name="buf">The buffer to read from.</param>
        /// <returns>The size, in bytes, of the block data that follows the header.</returns>
        protected int ReadBlockHeader(DataBuffer buf)
        {
            int size = SaveHelper.ReadBlockHeader(buf, out string tag);
            if (tag != BlockTag)
            {
                throw new SerializationException(Strings.Error_InvalidData_InvalidBlockTag, BlockTag, tag);
            }

            return size;
        }

        /// <summary>
        /// Writes the block header using this block's tag and an explicit size.
        /// </summary>
        /// <param name="buf">The buffer to write to.</param>
        /// <param name="size">The size, in bytes, of the block data to follow.</param>
        protected void WriteBlockHeader(DataBuffer buf, int size)
        {
            SaveHelper.WriteBlockHeader(buf, BlockTag, size);
        }

        /// <summary>
        /// Writes the block header using this block's tag and its expected size.
        /// </summary>
        /// <param name="buf">The buffer to write to.</param>
        protected void WriteBlockHeader(DataBuffer buf)
        {
            WriteBlockHeader(buf, SizeOf<TSelf>() - SaveHelper.BlockHeaderSize);
        }

        /// <summary>
        /// Verifies that the declared block size and the number of bytes read
        /// match this block's expected size.
        /// </summary>
        /// <param name="buf">The buffer that was read from.</param>
        /// <param name="declaredSize">The size declared in the block header.</param>
        protected void VerifyBlockSize(DataBuffer buf, int declaredSize)
        {
            VerifyBlockSize(buf, declaredSize, SizeOf<TSelf>());
        }

        /// <summary>
        /// Verifies that the declared block size and the number of bytes read
        /// match an explicit expected size.
        /// </summary>
        /// <param name="buf">The buffer that was read from.</param>
        /// <param name="declaredSize">The size declared in the block header.</param>
        /// <param name="expectedSize">The expected total size of the block.</param>
        protected void VerifyBlockSize(DataBuffer buf, int declaredSize, int expectedSize)
        {
            if (declaredSize != expectedSize - SaveHelper.BlockHeaderSize)
            {
                throw new SerializationException(Strings.Error_Serialization_BlockSizeMismatch,
                    expectedSize - SaveHelper.BlockHeaderSize, declaredSize);
            }

            if (buf.Offset != expectedSize)
            {
                throw new SerializationException(Strings.Error_Serialization_BlockSizeMismatch,
                    expectedSize, buf.Offset);
            }
        }
    }
}
