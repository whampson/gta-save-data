using Newtonsoft.Json;

namespace GTASaveData.SA
{
    /// <summary>
    /// Serialization parameters for <i>Grand Theft Auto: San Andreas</i> save files.
    /// </summary>
    public class SASaveParams : SerializationParams
    {
        [JsonIgnore] public bool IsMobile => FileLayout == SaveFileSA.FileLayouts.Mobile;
        [JsonIgnore] public bool IsPC => FileLayout == SaveFileSA.FileLayouts.PC;
        [JsonIgnore] public bool IsPS2 => FileLayout == SaveFileSA.FileLayouts.PS2;
        [JsonIgnore] public bool IsXbox => FileLayout == SaveFileSA.FileLayouts.Xbox;

        /// <summary>
        /// Gets the default serialization params for a given <see cref="FileLayout"/>.
        /// </summary>
        /// <returns>
        /// The default serialization params for the given file layout,
        /// or <c>null</c> if the file layout is not valid for San Andreas saves.
        /// </returns>
        public static SASaveParams GetDefaults(FileLayout t)
        {
            bool isValid = t.IsOneOf(SaveFileSA.FileLayouts.GetAll());
            if (!isValid)
                return null;

            SASaveParams p = new SASaveParams()
            {
                FileLayout = t,
                PaddingType = PaddingScheme.Skip,
                BigEndian = false,
            };
            return p;
        }
    }
}
