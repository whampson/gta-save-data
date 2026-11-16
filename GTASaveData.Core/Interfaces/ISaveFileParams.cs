namespace GTASaveData.Interfaces
{
    /// <summary>
    /// A set of serialization parameters that can produce default values for a
    /// given <see cref="FileLayout"/>.
    /// </summary>
    /// <typeparam name="T">The serialization params type.</typeparam>
    public interface ISaveFileParams<T>
        where T : SerializationParams
    {
        /// <summary>
        /// Creates the default params for the given file layout, or <c>null</c>
        /// if the layout is not valid for the game.
        /// </summary>
        static abstract T GetDefaults(FileLayout t);
    }
}
