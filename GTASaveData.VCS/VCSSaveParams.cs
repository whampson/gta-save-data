using GTASaveData.Interfaces;
using Newtonsoft.Json;

namespace GTASaveData.VCS
{
    public class VCSSaveParams : SerializationParams, ISaveFileParams<VCSSaveParams>
    {
        [JsonIgnore] public bool IsPS2 => FileLayout == VCSSave.FileLayouts.PS2;
        [JsonIgnore] public bool IsPSP => FileLayout == VCSSave.FileLayouts.PSP;

        public static VCSSaveParams GetDefaults(FileLayout t)
        {
            return GetDefaults<VCSSaveParams>(t, VCSSave.FileLayouts.GetAll());
        }
    }
}