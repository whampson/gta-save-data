using System.Collections.Generic;
using TestFramework;

namespace GTASaveData.GTA3.Tests
{
    public abstract class Base<T> : SaveDataObjectTestBase<T, GTA3SaveParams>
        where T : SaveDataObject, new()
    {
        public static IEnumerable<object[]> FileLayouts => new[]
        {
            new object[] { GTA3Save.FileLayouts.Android },
            new object[] { GTA3Save.FileLayouts.iOS },
            new object[] { GTA3Save.FileLayouts.PC },
            new object[] { GTA3Save.FileLayouts.PS2 },
            new object[] { GTA3Save.FileLayouts.PS2AU },
            new object[] { GTA3Save.FileLayouts.PS2JP },
            new object[] { GTA3Save.FileLayouts.Xbox },
            //new object[] { SaveFileGTA3.FileLayouts.DefinitiveEdition },
        };

        public static IEnumerable<object[]> TestFiles => new[]
        {
            new object[] { GTA3Save.FileLayouts.Android, "AS2" },
            new object[] { GTA3Save.FileLayouts.Android, "AS3" },
            new object[] { GTA3Save.FileLayouts.Android, "CAT2" },
            new object[] { GTA3Save.FileLayouts.Android, "LM1" },
            new object[] { GTA3Save.FileLayouts.Android, "LM1 NonGXTName" },
            new object[] { GTA3Save.FileLayouts.Android, "LM1 VehiclePool" },
            new object[] { GTA3Save.FileLayouts.Android, "RC2 iOSConversion" },
            new object[] { GTA3Save.FileLayouts.Android, "T4X4_1" },
            new object[] { GTA3Save.FileLayouts.Android, "T4X4_3" },
            new object[] { GTA3Save.FileLayouts.iOS, "CAT2" },
            new object[] { GTA3Save.FileLayouts.iOS, "CAT2 GTASnP" },
            new object[] { GTA3Save.FileLayouts.iOS, "JM2" },
            new object[] { GTA3Save.FileLayouts.iOS, "LM1" },
            new object[] { GTA3Save.FileLayouts.iOS, "LM3" },
            new object[] { GTA3Save.FileLayouts.iOS, "LM3 VehiclePool" },
            new object[] { GTA3Save.FileLayouts.iOS, "MEA4 VehiclePool" },
            new object[] { GTA3Save.FileLayouts.PC, "AS3" },
            new object[] { GTA3Save.FileLayouts.PC, "CAT2" },
            new object[] { GTA3Save.FileLayouts.PC, "CAT2 SpecialVehicles1" },
            new object[] { GTA3Save.FileLayouts.PC, "CAT2 SpecialVehicles2" },
            new object[] { GTA3Save.FileLayouts.PC, "CAT2 SpecialVehicles3" },
            new object[] { GTA3Save.FileLayouts.PC, "CAT2 VehiclePool" },
            new object[] { GTA3Save.FileLayouts.PC, "JM4" },
            new object[] { GTA3Save.FileLayouts.PC, "LM1" },
            new object[] { GTA3Save.FileLayouts.PC, "RC1" },
            new object[] { GTA3Save.FileLayouts.PC, "RC3" },
            new object[] { GTA3Save.FileLayouts.PC, "T4X4_1" },
            new object[] { GTA3Save.FileLayouts.PC, "T4X4_3" },
            new object[] { GTA3Save.FileLayouts.PS2, "CAT2" },
            new object[] { GTA3Save.FileLayouts.PS2, "LM1" },
            new object[] { GTA3Save.FileLayouts.PS2, "LM1 EUv1" },
            new object[] { GTA3Save.FileLayouts.PS2, "LM1 EUv2" },
            new object[] { GTA3Save.FileLayouts.PS2, "LM1 US" },
            new object[] { GTA3Save.FileLayouts.PS2, "LM1 VehiclePool" },
            new object[] { GTA3Save.FileLayouts.PS2, "T4X4_1" },
            new object[] { GTA3Save.FileLayouts.PS2, "100 PALv140" },
            new object[] { GTA3Save.FileLayouts.PS2AU, "AS3" },
            new object[] { GTA3Save.FileLayouts.PS2AU, "CAT2" },
            new object[] { GTA3Save.FileLayouts.PS2AU, "T4X4_2" },
            new object[] { GTA3Save.FileLayouts.PS2JP, "LM1" },
            new object[] { GTA3Save.FileLayouts.PS2JP, "LM2" },
            new object[] { GTA3Save.FileLayouts.PS2JP, "LM2 Cheats" },
            new object[] { GTA3Save.FileLayouts.Xbox, "CAT2" },
            new object[] { GTA3Save.FileLayouts.Xbox, "DIAB2" },
            new object[] { GTA3Save.FileLayouts.Xbox, "JM5" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LM1 1" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LM1 2" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LM1 99Packages" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LM1 ChainGame100" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LM1 VehiclePool" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LM5" },
            new object[] { GTA3Save.FileLayouts.Xbox, "LOVE2" },
            new object[] { GTA3Save.FileLayouts.PCDE, "CAT2" },
            new object[] { GTA3Save.FileLayouts.PCDE, "HM_4" },
            new object[] { GTA3Save.FileLayouts.PCDE, "LM1" },
            new object[] { GTA3Save.FileLayouts.PCDE, "LOVE1" },
            new object[] { GTA3Save.FileLayouts.PCDE, "LOVE7" },
            new object[] { GTA3Save.FileLayouts.PCDE, "RC2" },
            new object[] { GTA3Save.FileLayouts.PCDE, "YD2" },
            new object[] { GTA3Save.FileLayouts.PCDE, "HM_5" },
            new object[] { GTA3Save.FileLayouts.PCDE, "JM1" },
            new object[] { GTA3Save.FileLayouts.PCDE, "RM4" },
            new object[] { GTA3Save.FileLayouts.PCDE, "KM4" },
            new object[] { GTA3Save.FileLayouts.PCDE, "AS1" },
        };

        public static IEnumerable<object[]> NonGTA3Files => new[]
        {
            new object[] { Game.SA, "PC", "CASINO3" },
            new object[] { Game.VC, "PC", "COK_2" },
            new object[] { Game.LCS, "Android", "MAC3" },
            new object[] { Game.VCS, "PS2", "DIA_C05" },
        };
    }
}
