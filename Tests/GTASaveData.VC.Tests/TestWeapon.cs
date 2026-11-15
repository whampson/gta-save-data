using Bogus;
using Xunit;

namespace GTASaveData.VC.Tests
{
    public class TestWeapon : Base<Weapon>
    {
        public override Weapon GenerateTestObject(VCSaveParams p)
        {
            Faker<Weapon> model = new Faker<Weapon>()
                .RuleFor(x => x.Type, f => f.PickRandom<WeaponType>())
                .RuleFor(x => x.State, f => f.PickRandom<WeaponState>())
                .RuleFor(x => x.AmmoInClip, f => f.Random.UInt())
                .RuleFor(x => x.AmmoInClip, f => f.Random.UInt())
                .RuleFor(x => x.Unknown, f => (!p.IsPS2) ? f.Random.Bool() : default);

            return model.Generate();
        }

        [Theory]
        [MemberData(nameof(FileLayouts))]
        public void RandomDataSerialization(VCSaveParams p)
        {
            Weapon x0 = GenerateTestObject(p);
            Weapon x1 = CreateSerializedCopy(x0, p, out byte[] data);

            Assert.Equal(x0.Type, x1.Type);
            Assert.Equal(x0.State, x1.State);
            Assert.Equal(x0.AmmoInClip, x1.AmmoInClip);
            Assert.Equal(x0.AmmoInClip, x1.AmmoInClip);
            Assert.Equal(x0.Unknown, x1.Unknown);

            Assert.Equal(x0, x1);
            Assert.Equal(GetSizeOfTestObject(x0, p), data.Length);
        }

        [Fact]
        public void CopyConstructor()
        {
            Weapon x0 = GenerateTestObject();
            Weapon x1 = new Weapon(x0);

            Assert.Equal(x0, x1);
        }
    }
}
