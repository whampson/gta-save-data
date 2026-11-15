﻿using Newtonsoft.Json;

namespace GTASaveData.VCS
{
    public class VCSSaveParams : SerializationParams
    {
        [JsonIgnore] public bool IsPS2 => FileLayout == SaveFileVCS.FileLayouts.PS2;
        [JsonIgnore] public bool IsPSP => FileLayout == SaveFileVCS.FileLayouts.PSP;

        public static VCSSaveParams GetDefaults(FileLayout t)
        {
            return GetDefaults<VCSSaveParams>(t, SaveFileVCS.FileLayouts.GetAll());
        }
    }
}