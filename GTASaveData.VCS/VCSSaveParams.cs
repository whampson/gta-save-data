﻿using Newtonsoft.Json;

namespace GTASaveData.VCS
{
    public class VCSSaveParams : SerializationParams
    {
        [JsonIgnore] public bool IsPS2 => FileLayout == SaveFileVCS.FileLayouts.PS2;
        [JsonIgnore] public bool IsPSP => FileLayout == SaveFileVCS.FileLayouts.PSP;

        public static VCSSaveParams GetDefaults(FileLayout t)
        {
            bool isValid = t.IsOneOf(SaveFileVCS.FileLayouts.GetAll());
            if (!isValid)
                return null;

            VCSSaveParams p = new VCSSaveParams() {
                FileLayout = t,
                PaddingType = PaddingScheme.Skip,
                BigEndian = false,
            };
            return p;
        }
    }
}