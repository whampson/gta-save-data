using System.Collections.Generic;
using TestFramework;

namespace GTASaveData.SA.Tests
{
    public abstract class Base<T> : SaveDataObjectTestBase<T, SASaveParams>
        where T : SaveDataObject, new()
    {
        public static IEnumerable<object[]> FileLayouts => new[]
        {
            // TODO: 360 and PS3?

            //new object[] { SASaveParams.GetDefaults(SaveFileSA.FileLayouts.Mobile) },
            new object[] { SASaveParams.GetDefaults(SaveFileSA.FileLayouts.PC) },
            //new object[] { SASaveParams.GetDefaults(SaveFileSA.FileLayouts.PS2) },
            //new object[] { SASaveParams.GetDefaults(SaveFileSA.FileLayouts.Xbox) },
        };

        public static IEnumerable<object[]> TestFiles => new[]
{
            new object[] { SaveFileSA.FileLayouts.PC, "BCES4_2" },
            new object[] { SaveFileSA.FileLayouts.PC, "CASINO3" },
            new object[] { SaveFileSA.FileLayouts.PC, "CASINO6" },
            new object[] { SaveFileSA.FileLayouts.PC, "GROVE_1" },
            new object[] { SaveFileSA.FileLayouts.PC, "RIOT_4" },
            new object[] { SaveFileSA.FileLayouts.PC, "STAD_01" },
            new object[] { SaveFileSA.FileLayouts.PC, "STAD_03" },
            new object[] { SaveFileSA.FileLayouts.PC, "STRAP_4" },
            new object[] { SaveFileSA.FileLayouts.PC, "EOTL_100_1" }, // https://www.gtainside.com/sanandreas/savegames/203413-100-save-files-for-xbox-ps2-and-pc/
            new object[] { SaveFileSA.FileLayouts.PC, "EOTL_100_2" }, // https://www.gtainside.com/sanandreas/savegames/203413-100-save-files-for-xbox-ps2-and-pc/
        };

        // TODO: add these to the above list when proper PS2 support added
        public static IEnumerable<object[]> PS2TestFiles => new[]
        {
            new object[] { SaveFileSA.FileLayouts.PS2, "EOTL_1" },                       // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/10613 (Action Replay Max)
            new object[] { SaveFileSA.FileLayouts.PS2, "EOTL_2" },                       // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/10613 (Action Replay Max)
            new object[] { SaveFileSA.FileLayouts.PS2, "8TRACK_V300" },                  // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/25084 (Godfazer, v3.00)
            new object[] { SaveFileSA.FileLayouts.PS2, "EOTL_V101" },                    // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/25085 (Godfazer, v1.01)
            new object[] { SaveFileSA.FileLayouts.PS2, "EOTL_103_1" },                   // https://www.gtainside.com/sanandreas/savegames/203413-100-save-files-for-xbox-ps2-and-pc/ (PS2 1.03)
            new object[] { SaveFileSA.FileLayouts.PS2, "EOTL_103_2" },                   // https://www.gtainside.com/sanandreas/savegames/203413-100-save-files-for-xbox-ps2-and-pc/ (PS2 1.03)
            new object[] { SaveFileSA.FileLayouts.PS2, "XPORT_PAL_IntoTheCountry" },     // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/35720 (X-Port, PAL v1.03)
            new object[] { SaveFileSA.FileLayouts.PS2, "XPORT_PAL_IntoTheCountry_100" }, // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/5723 (X-Port, PAL, 100%)
            new object[] { SaveFileSA.FileLayouts.PS2, "XPORT_PAL_GrayImports" },        // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/5419 (X-Port, PAL)
            new object[] { SaveFileSA.FileLayouts.PS2, "XPORT_PAL_BreakingTheBank" },    // https://gamefaqs.gamespot.com/ps2/914983-grand-theft-auto-san-andreas/saves/29369 (X-Port, PAL v3.00)
        };

        // TODO: add these to the above list when proper Xbox support added
        public static IEnumerable<object[]> XboxTestFiles => new[]
        {
            new object[] { SaveFileSA.FileLayouts.Xbox, "XBOX_1" }, // https://www.gtainside.com/sanandreas/savegames/203413-100-save-files-for-xbox-ps2-and-pc/
            new object[] { SaveFileSA.FileLayouts.Xbox, "XBOX_2" }, // https://www.gtainside.com/sanandreas/savegames/203413-100-save-files-for-xbox-ps2-and-pc/
        };

        public static IEnumerable<object[]> NonSAFiles => new[]
        {
            new object[] { Game.VCS, "PS2", "DIA_C05" },
            new object[] { Game.LCS, "Android", "MAC3" },
        };
    }
}
