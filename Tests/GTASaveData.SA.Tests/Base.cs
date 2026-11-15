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
        };
    }
}
