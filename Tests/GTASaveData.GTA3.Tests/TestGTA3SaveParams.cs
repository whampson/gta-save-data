using Xunit;

namespace GTASaveData.GTA3.Tests
{
    public class TestGTA3SaveParams
    {
        [Fact]
        public void CopyConstructor()
        {
            GTA3SaveParams p = new GTA3SaveParams
            {
                FileLayout = GTA3Save.FileLayouts.PS2,
                BigEndian = true,
                PaddingType = PaddingScheme.Zero,
                PaddingBytes = new byte[] { 1, 2 },
                WorkBufferSize = 1111,
                MaxNumPaddingBlocks = 2222,
                LastMissionPassedNameLength = 3333,
                NumContacts = 4444,
                NumCollectives = 5555,
                NumBuildingSwaps = 6666,
                NumInvisibilitySettings = 7777,
                NumLocalVariables = 8888,
                StackDepth = 9999,
                NumGarages = 1010,
            };

            GTA3SaveParams copy = new GTA3SaveParams(p);

            Assert.Equal(p.FileLayout, copy.FileLayout);
            Assert.Equal(p.BigEndian, copy.BigEndian);
            Assert.Equal(p.PaddingType, copy.PaddingType);
            Assert.Equal(p.PaddingBytes, copy.PaddingBytes);
            Assert.Equal(p.WorkBufferSize, copy.WorkBufferSize);
            Assert.Equal(p.MaxNumPaddingBlocks, copy.MaxNumPaddingBlocks);
            Assert.Equal(p.LastMissionPassedNameLength, copy.LastMissionPassedNameLength);
            Assert.Equal(p.NumContacts, copy.NumContacts);
            Assert.Equal(p.NumCollectives, copy.NumCollectives);
            Assert.Equal(p.NumBuildingSwaps, copy.NumBuildingSwaps);
            Assert.Equal(p.NumInvisibilitySettings, copy.NumInvisibilitySettings);
            Assert.Equal(p.NumLocalVariables, copy.NumLocalVariables);
            Assert.Equal(p.StackDepth, copy.StackDepth);
            Assert.Equal(p.NumGarages, copy.NumGarages);
        }
    }
}
