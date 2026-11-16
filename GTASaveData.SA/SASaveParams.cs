using GTASaveData.Interfaces;
using Newtonsoft.Json;

namespace GTASaveData.SA
{
    /// <summary>
    /// Serialization parameters for <i>Grand Theft Auto: San Andreas</i> save files.
    /// </summary>
    public class SASaveParams : SerializationParams, ISaveFileParams<SASaveParams>
    {
        [JsonIgnore] public bool IsMobile => FileLayout == SASave.FileLayouts.Mobile;
        [JsonIgnore] public bool IsPC => FileLayout == SASave.FileLayouts.PC;
        [JsonIgnore] public bool IsPS2 => FileLayout == SASave.FileLayouts.PS2;
        [JsonIgnore] public bool IsXbox => FileLayout == SASave.FileLayouts.Xbox;

        /// <summary>
        /// Gets the default serialization params for a given <see cref="FileLayout"/>.
        /// </summary>
        /// <returns>
        /// The default serialization params for the given file layout,
        /// or <c>null</c> if the file layout is not valid for San Andreas saves.
        /// </returns>
        public static SASaveParams GetDefaults(FileLayout t)
        {
            return GetDefaults<SASaveParams>(t, SASave.FileLayouts.GetAll());
        }
    }
}
