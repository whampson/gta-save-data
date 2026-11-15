using System;

namespace GTASaveData
{
    /// <summary>
    /// A <see cref="FileLayout"/> identifies the physical layout of a save file by a unique
    /// string identifier.
    /// </summary>
    /// <remarks>
    /// Many games exhibit minor layout differences between platforms. For example, the data in
    /// GTA3's PS2 and PC save files are packaged differently in terms of how the blocks are
    /// written, and the mobile titles use either 32- or 64-bit pointers. A <see cref="FileLayout"/>
    /// disambiguates these layouts. It does NOT reveal the game script version or other content
    /// differences: a single layout can be produced by multiple platforms, and distinct scripts
    /// can share a layout.
    /// <para/>
    /// <see cref="FileLayout"/> deliberately carries no flags. Platform-specific traits
    /// (pointer width, endianness, block packing) belong either in a game's own layout
    /// definitions (as distinct identifiers) or in that game's <see cref="SerializationParams"/> subclass.
    /// </remarks>
    public readonly struct FileLayout : IEquatable<FileLayout>
    {
        /// <summary>
        /// Placeholder generic <see cref="FileLayout"/>.
        /// </summary>
        public static readonly FileLayout Default = new FileLayout("");

        private readonly string m_id;

        /// <summary>
        /// A short identifier for this layout.
        /// </summary>
        public string Id => m_id ?? "";

        /// <summary>
        /// Creates a new <see cref="FileLayout"/>.
        /// </summary>
        /// <param name="id">A short identifier.</param>
        public FileLayout(string id)
        {
            m_id = id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is FileLayout layout && Equals(layout);
        }

        public bool Equals(FileLayout other)
        {
            return Id.Equals(other.Id);
        }

        /// <summary>
        /// Determines whether this <see cref="FileLayout"/> is one of the specified layouts.
        /// </summary>
        /// <param name="layouts">The layouts to test against.</param>
        /// <returns>
        /// <c>true</c> if this layout is equal to any of the specified layouts; otherwise, <c>false</c>.
        /// </returns>
        public bool IsOneOf(params FileLayout[] layouts)
        {
            if (layouts == null)
                return false;

            for (int i = 0; i < layouts.Length; i++)
            {
                if (Equals(layouts[i]))
                    return true;
            }

            return false;
        }

        public override string ToString()
        {
            return Id;
        }

        public static bool operator ==(FileLayout left, FileLayout right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(FileLayout left, FileLayout right)
        {
            return !left.Equals(right);
        }
    }
}
