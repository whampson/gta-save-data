using System.Collections.Generic;
using TestFramework;

namespace GTASaveData.VC.Tests
{
    public abstract class Base<T> : SaveDataObjectTestBase<T, VCSaveParams>
        where T : SaveDataObject, new()
    {
        public static IEnumerable<object[]> FileLayouts => new[]
        {
            new object[] { VCSaveParams.GetDefaults(VCSave.FileLayouts.Android) },
            new object[] { VCSaveParams.GetDefaults(VCSave.FileLayouts.iOS) },
            new object[] { VCSaveParams.GetDefaults(VCSave.FileLayouts.PC) },
            new object[] { VCSaveParams.GetDefaults(VCSave.FileLayouts.PC_Steam) },
            //new object[] { VCSaveParams.GetDefaults(VCSave.FileLayouts.PS2) },
            //new object[] { VCSaveParams.GetDefaults(VCSave.FileLayouts.Xbox) },
        };

        public static IEnumerable<object[]> TestFiles => new[]
        {
            new object[] { VCSave.FileLayouts.Android, "CAP_1" },
            new object[] { VCSave.FileLayouts.Android, "COK_4" },
            new object[] { VCSave.FileLayouts.Android, "CUB_1" },
            new object[] { VCSave.FileLayouts.Android, "FIN_1 0" },
            new object[] { VCSave.FileLayouts.Android, "FIN_1 1" },
            new object[] { VCSave.FileLayouts.Android, "LAW_3" },
            new object[] { VCSave.FileLayouts.iOS, "FIN_1 0" },
            new object[] { VCSave.FileLayouts.iOS, "FIN_1 1" },
            new object[] { VCSave.FileLayouts.iOS, "FIN_1 2" },
            new object[] { VCSave.FileLayouts.iOS, "ITBEG" },
            new object[] { VCSave.FileLayouts.PC, "COK_2" },
            new object[] { VCSave.FileLayouts.PC, "CREAM" },
            new object[] { VCSave.FileLayouts.PC, "FIN_1" },
            new object[] { VCSave.FileLayouts.PC, "ITBEG" },
            new object[] { VCSave.FileLayouts.PC, "ITBEG Japan" },
            new object[] { VCSave.FileLayouts.PC, "ITBEG StarterSave" },
            new object[] { VCSave.FileLayouts.PC, "JOB_5" },
            new object[] { VCSave.FileLayouts.PC, "TEX_3" },
            new object[] { VCSave.FileLayouts.PC_Steam, "BUD_3" },
            new object[] { VCSave.FileLayouts.PC_Steam, "COK_3" },
            new object[] { VCSave.FileLayouts.PC_Steam, "FIN_1" },
        };

        // TODO: add these to the above list when proper PS2 and Xbox support added
        public static IEnumerable<object[]> PS2AndXboxTestFiles => new[]
        {
            new object[] { VCSave.FileLayouts.PS2, "CREAM" },
            new object[] { VCSave.FileLayouts.PS2, "FIN_1 1" },
            new object[] { VCSave.FileLayouts.PS2, "FIN_1 2" },
            new object[] { VCSave.FileLayouts.PS2, "FIN_1 3" },
            new object[] { VCSave.FileLayouts.PS2, "TEX_1" },
            new object[] { VCSave.FileLayouts.PS2, "TEX_2" },
            new object[] { VCSave.FileLayouts.Xbox, "CAP_1" },
            new object[] { VCSave.FileLayouts.Xbox, "FIN_1" },
            new object[] { VCSave.FileLayouts.Xbox, "LAW_2" },
        };

        public static IEnumerable<object[]> NonVCFiles => new[]
        {
            new object[] { Game.SA, "PC", "CASINO3" },
            new object[] { Game.GTA3, "PC", "CAT2" },
            new object[] { Game.LCS, "Android", "MAC3" },
            new object[] { Game.VCS, "PS2", "DIA_C05" },
        };
    }
}
