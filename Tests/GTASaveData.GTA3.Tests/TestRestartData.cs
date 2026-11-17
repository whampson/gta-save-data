using Bogus;
using TestFramework;
using Xunit;

namespace GTASaveData.GTA3.Tests
{
    public class TestRestartData : Base<RestartData>
    {
        public override RestartData GenerateTestObject(GTA3SaveParams p)
        {
            Faker<RestartData> model = new Faker<RestartData>()
                .RuleFor(x => x.WastedRestartPoints, Generator.Array(RestartData.MaxNumWastedRestarts, g => Generator.Generate<RestartPoint, TestRestartPoint, GTA3SaveParams>(p)))
                .RuleFor(x => x.BustedRestartPoints, Generator.Array(RestartData.MaxNumBustedRestarts, g => Generator.Generate<RestartPoint, TestRestartPoint, GTA3SaveParams>(p)))
                .RuleFor(x => x.NumberOfWastedRestartPoints, f => f.Random.Short())
                .RuleFor(x => x.NumberOfBustedRestartPoints, f => f.Random.Short())
                .RuleFor(x => x.OverrideNextRestart, f => f.Random.Bool())
                .RuleFor(x => x.OverrideRestartPoint, f => Generator.Generate<RestartPoint, TestRestartPoint, GTA3SaveParams>(p))
                .RuleFor(x => x.FadeInAfterNextDeath, f => f.Random.Bool())
                .RuleFor(x => x.FadeInAfterNextArrest, f => f.Random.Bool())
                .RuleFor(x => x.OverrideHospitalLevel, f => f.PickRandom<Level>())
                .RuleFor(x => x.OverridePoliceStationLevel, f => f.PickRandom<Level>());

            return model.Generate();
        }

        [Theory]
        [MemberData(nameof(FileLayouts))]
        public void RandomDataSerialization(FileLayout t)
        {
            GTA3SaveParams p = GTA3SaveParams.GetDefaults(t);
            RestartData x0 = GenerateTestObject(p);
            RestartData x1 = CreateSerializedCopy(x0, p, out byte[] data);

            Assert.Equal(x0.WastedRestartPoints, x1.WastedRestartPoints);
            Assert.Equal(x0.BustedRestartPoints, x1.BustedRestartPoints);
            Assert.Equal(x0.NumberOfWastedRestartPoints, x1.NumberOfWastedRestartPoints);
            Assert.Equal(x0.NumberOfBustedRestartPoints, x1.NumberOfBustedRestartPoints);
            Assert.Equal(x0.OverrideNextRestart, x1.OverrideNextRestart);
            Assert.Equal(x0.OverrideRestartPoint, x1.OverrideRestartPoint);
            Assert.Equal(x0.FadeInAfterNextDeath, x1.FadeInAfterNextDeath);
            Assert.Equal(x0.FadeInAfterNextArrest, x1.FadeInAfterNextArrest);
            Assert.Equal(x0.OverrideHospitalLevel, x1.OverrideHospitalLevel);
            Assert.Equal(x0.OverridePoliceStationLevel, x1.OverridePoliceStationLevel);

            Assert.Equal(x0, x1);
            Assert.Equal(GetSizeOfTestObject(x0, p), data.Length);
        }


        [Theory]
        [MemberData(nameof(FileLayouts))]
        public void CopyConstructor(FileLayout t)
        {
            GTA3SaveParams p = GTA3SaveParams.GetDefaults(t);
            RestartData x0 = GenerateTestObject(p);
            RestartData x1 = new RestartData(x0);

            Assert.Equal(x0, x1);
        }
    }
}
