using System;

namespace GTASaveData
{
    public class SerializationParams
    {
        public bool BigEndian { get; set; }
        public PaddingScheme PaddingType { get; set; }
        public byte[] PaddingBytes { get; set; }

        /// <summary>
        /// The file layout used to read and write this save.
        /// </summary>
        public FileLayout FileLayout { get; set; }

        public SerializationParams()
        {
            BigEndian = false;
            PaddingType = PaddingScheme.Skip;
            PaddingBytes = new byte[0];
        }

        public SerializationParams(SerializationParams other)
        {
            BigEndian = other.BigEndian;
            PaddingType = other.PaddingType;
            PaddingBytes = new byte[other.PaddingBytes.Length];
            Array.Copy(other.PaddingBytes, PaddingBytes, PaddingBytes.Length);
            FileLayout = other.FileLayout;
        }

        /// <summary>
        /// Creates the default params for a given <see cref="FileLayout"/>.
        /// </summary>
        /// <typeparam name="T">The concrete serialization params type.</typeparam>
        /// <param name="t">The file layout.</param>
        /// <param name="validLayouts">The layouts supported by the game.</param>
        /// <param name="configure">Optional callback for game-specific adjustments.</param>
        /// <returns>
        /// The default params for the given file layout, or <c>null</c> if the
        /// file layout is not valid for the game.
        /// </returns>
        protected static T GetDefaults<T>(FileLayout t, FileLayout[] validLayouts, Action<T> configure = null)
            where T : SerializationParams, new()
        {
            if (!t.IsOneOf(validLayouts))
            {
                return null;
            }

            T p = new T() { FileLayout = t };
            configure?.Invoke(p);
            return p;
        }
    }
}
