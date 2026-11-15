using System.Collections.Generic;
using TestFramework;

namespace GTASaveData.VCS.Tests
{
    public abstract class Base<T> : SaveDataObjectTestBase<T, VCSSaveParams>
        where T : SaveDataObject, new()
    {
        public static IEnumerable<object[]> FileLayouts => new[]
        {
            new object[] { VCSSaveParams.GetDefaults(SaveFileVCS.FileLayouts.PS2) },
            new object[] { VCSSaveParams.GetDefaults(SaveFileVCS.FileLayouts.PSP) },
        };

        public static IEnumerable<object[]> TestFiles => new[]
        {
             new object[] { SaveFileVCS.FileLayouts.PS2, "PHI_A02" },
             new object[] { SaveFileVCS.FileLayouts.PS2, "DIA_C05" },
             new object[] { SaveFileVCS.FileLayouts.PS2, "LAN_C04" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "DIA_C04" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "DIA_C05" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "DIA_C05 2" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "DIA_C05 3" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "JER_A01" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "JER_A03" },
             new object[] { SaveFileVCS.FileLayouts.PSP, "LAN_B06" },
        };
    }
}
