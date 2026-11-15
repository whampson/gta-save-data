using Newtonsoft.Json;

namespace GTASaveData.VC
{
    /// <summary>
    /// Serialization parameters for <i>Grand Theft Auto: Vice City</i> save files.
    /// </summary>
    public class VCSaveParams : SerializationParamsGTA3VC
    {
        public const int DefaultWorkBufferSize = 55000;
        public const int DefaultWorkBufferSizeMobile = 0x10000;

        [JsonIgnore] public bool IsAndroid => FileLayout == SaveFileVC.FileLayouts.Android;
        [JsonIgnore] public bool IsiOS => FileLayout == SaveFileVC.FileLayouts.iOS;
        [JsonIgnore] public bool IsMobile => IsAndroid || IsiOS;
        [JsonIgnore] public bool IsSteam => FileLayout == SaveFileVC.FileLayouts.PC_Steam;
        [JsonIgnore] public bool IsPC => FileLayout == SaveFileVC.FileLayouts.PC || IsSteam;
        [JsonIgnore] public bool IsPS2 => FileLayout == SaveFileVC.FileLayouts.PS2;
        [JsonIgnore] public bool IsXbox => FileLayout == SaveFileVC.FileLayouts.Xbox;
        [JsonIgnore] public bool IsJapanese => false;   // no Japanese layout exists for VC

        public VCSaveParams() : base()
        {
            WorkBufferSize = DefaultWorkBufferSize;
        }

        public VCSaveParams(VCSaveParams other) : base(other)
        {
        }

        /// <summary>
        /// Gets the default serialization params for a given <see cref="FileLayout"/>.
        /// </summary>
        /// <remarks>
        /// Supported file layouts for Vice City saves are located in <see cref="SaveFileVC.FileLayouts"/>.
        /// </remarks>
        /// <returns>
        /// The default serialization params for the given file layout,
        /// or <c>null</c> if the file layout is not valid for Vice City saves.
        /// </returns>
        public static VCSaveParams GetDefaults(FileLayout t)
        {
            bool isValid = t.IsOneOf(SaveFileVC.FileLayouts.GetAll());
            if (!isValid)
            {
                return null;
            }

            VCSaveParams p = new VCSaveParams() { FileLayout = t };
            if (p.IsMobile)
            {
                p.WorkBufferSize = DefaultWorkBufferSizeMobile;
            }

            return p;
        }
    }
}
