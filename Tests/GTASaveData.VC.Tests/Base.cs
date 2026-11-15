using System.Collections.Generic;
using TestFramework;

namespace GTASaveData.VC.Tests
{
    public abstract class Base<T> : SaveDataObjectTestBase<T, VCSaveParams>
        where T : SaveDataObject, new()
    {
        public static IEnumerable<object[]> FileLayouts => new[]
        {
            new object[] { VCSaveParams.GetDefaults(SaveFileVC.FileLayouts.Android) },
            new object[] { VCSaveParams.GetDefaults(SaveFileVC.FileLayouts.iOS) },
            new object[] { VCSaveParams.GetDefaults(SaveFileVC.FileLayouts.PC) },
            new object[] { VCSaveParams.GetDefaults(SaveFileVC.FileLayouts.PC_Steam) },
            //new object[] { VCSaveParams.GetDefaults(SaveFileVC.FileLayouts.PS2) },
            //new object[] { VCSaveParams.GetDefaults(SaveFileVC.FileLayouts.Xbox) },
        };

        public static IEnumerable<object[]> TestFiles => new[]
        {
            new object[] { SaveFileVC.FileLayouts.Android, "CAP_1" },
            new object[] { SaveFileVC.FileLayouts.Android, "COK_4" },
            new object[] { SaveFileVC.FileLayouts.Android, "CUB_1" },
            new object[] { SaveFileVC.FileLayouts.Android, "FIN_1 0" },
            new object[] { SaveFileVC.FileLayouts.Android, "FIN_1 1" },
            new object[] { SaveFileVC.FileLayouts.Android, "LAW_3" },
            new object[] { SaveFileVC.FileLayouts.iOS, "FIN_1 0" },
            new object[] { SaveFileVC.FileLayouts.iOS, "FIN_1 1" },
            new object[] { SaveFileVC.FileLayouts.iOS, "FIN_1 2" },
            new object[] { SaveFileVC.FileLayouts.iOS, "ITBEG" },
            new object[] { SaveFileVC.FileLayouts.PC, "COK_2" },
            new object[] { SaveFileVC.FileLayouts.PC, "CREAM" },
            new object[] { SaveFileVC.FileLayouts.PC, "FIN_1" },
            new object[] { SaveFileVC.FileLayouts.PC, "ITBEG" },
            new object[] { SaveFileVC.FileLayouts.PC, "ITBEG Japan" },
            new object[] { SaveFileVC.FileLayouts.PC, "ITBEG StarterSave" },
            new object[] { SaveFileVC.FileLayouts.PC, "JOB_5" },
            new object[] { SaveFileVC.FileLayouts.PC, "TEX_3" },
            new object[] { SaveFileVC.FileLayouts.PC_Steam, "BUD_3" },
            new object[] { SaveFileVC.FileLayouts.PC_Steam, "COK_3" },
            new object[] { SaveFileVC.FileLayouts.PC_Steam, "FIN_1" },
        };

        // TODO: add these to the above list when proper PS2 and Xbox support added
        public static IEnumerable<object[]> PS2AndXboxTestFiles => new[]
        {
            new object[] { SaveFileVC.FileLayouts.PS2, "CREAM" },
            new object[] { SaveFileVC.FileLayouts.PS2, "FIN_1 1" },
            new object[] { SaveFileVC.FileLayouts.PS2, "FIN_1 2" },
            new object[] { SaveFileVC.FileLayouts.PS2, "FIN_1 3" },
            new object[] { SaveFileVC.FileLayouts.PS2, "TEX_1" },
            new object[] { SaveFileVC.FileLayouts.PS2, "TEX_2" },
            new object[] { SaveFileVC.FileLayouts.Xbox, "CAP_1" },
            new object[] { SaveFileVC.FileLayouts.Xbox, "FIN_1" },
            new object[] { SaveFileVC.FileLayouts.Xbox, "LAW_2" },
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
