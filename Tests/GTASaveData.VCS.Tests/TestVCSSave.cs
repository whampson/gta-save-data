using Bogus;
using System;
using System.Linq;
using TestFramework;
using Xunit;

namespace GTASaveData.VCS.Tests
{
    public class TestVCSSave : Base<VCSSave>
    {
        public override VCSSave GenerateTestObject(VCSSaveParams p)
        {
            Faker<VCSSave> model = new Faker<VCSSave>()
                .RuleFor(x => x.FileLayout, p.FileLayout)
                .RuleFor(x => x.SimpleVars, Generator.Generate<SimpleVariables, TestSimpleVariables, VCSSaveParams>(p))
                .RuleFor(x => x.Scripts, Generator.Generate<ScriptData, TestScriptData, VCSSaveParams>(p))
                // .RuleFor(x => x.Garages, Generator.Generate<GarageData, TestGarageData>(format))
                // .RuleFor(x => x.PlayerInfo, Generator.Generate<PlayerInfo, TestPlayerInfo>(format))
                // .RuleFor(x => x.Stats, Generator.Generate<Stats, TestStats>(format))
                ;

            return model.Generate();
        }

        [Theory]
        [MemberData(nameof(TestFiles))]
        public void FileFormatDetection(FileLayout expectedFormat, string filename)
        {
            string path = TestData.GetTestDataPath(Game.VCS, expectedFormat, filename);
            VCSSave.TryDetectFileLayout(path, out FileLayout detectedFormat);

            Assert.Equal(expectedFormat, detectedFormat);
        }

        [Theory]
        [MemberData(nameof(FileLayouts))]
        public void RandomDataSerialization(VCSSaveParams p)
        {
            VCSSave x0 = GenerateTestObject(p);
            VCSSave x1 = CreateSerializedCopy(x0, p, out byte[] data);

            AssertSavesAreEqual(x0, x1);
            AssertCheckSumValid(data, p.FileLayout);
            Assert.Equal(GetSizeOfTestObject(x0, p), data.Length);
        }

        [Theory]
        [MemberData(nameof(TestFiles))]
        public void RealDataSerialization(FileLayout format, string filename)
        {
            string path = TestData.GetTestDataPath(Game.VCS, format, filename);

            VCSSave x0 = VCSSave.Load(path, format);
            VCSSaveParams p = VCSSaveParams.GetDefaults(format);
            VCSSave x1 = CreateSerializedCopy(x0, p, out byte[] data);

            AssertSavesAreEqual(x0, x1);
            AssertCheckSumValid(data, format);
            Assert.Equal(GetSizeOfTestObject(x0, p), data.Length);
        }

        [Fact]
        public void CopyConstructor()
        {
            VCSSave x0 = GenerateTestObject();
            VCSSave x1 = new VCSSave(x0);

            Assert.Equal(x0, x1);
        }

        private void AssertSavesAreEqual(VCSSave x0, VCSSave x1)
        {
            Assert.Equal(x0.SimpleVars, x1.SimpleVars);
            Assert.Equal(x0.Scripts, x1.Scripts);
            Assert.Equal(x0.Garages, x1.Garages);
            Assert.Equal(x0.PlayerInfo, x1.PlayerInfo);
            Assert.Equal(x0.Stats, x1.Stats);
            Assert.Equal(x0, x1);
        }

        private void AssertCheckSumValid(byte[] data, FileLayout format)
        {
            if (format == VCSSave.FileLayouts.PS2)
            {
                int sumOffset = data.Length - 4;
                int calculatedSum = data.Take(sumOffset).Sum(x => x);
                int storedSum = BitConverter.ToInt32(data, sumOffset);
                Assert.Equal(calculatedSum, storedSum);
            }
        }
    }
}
