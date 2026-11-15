using Xunit;

namespace GTASaveData.VC.Tests
{
    public class TestVCSaveParams
    {
        [Fact]
        public void CopyConstructor()
        {
            VCSaveParams p = new VCSaveParams
            {
                FileLayout = SaveFileVC.FileLayouts.PC,
                BigEndian = true,
                PaddingType = PaddingScheme.Zero,
                PaddingBytes = new byte[] { 3, 4 },
                WorkBufferSize = 12345,
            };

            VCSaveParams copy = new VCSaveParams(p);

            Assert.Equal(p.FileLayout, copy.FileLayout);
            Assert.Equal(p.BigEndian, copy.BigEndian);
            Assert.Equal(p.PaddingType, copy.PaddingType);
            Assert.Equal(p.PaddingBytes, copy.PaddingBytes);
            Assert.Equal(p.WorkBufferSize, copy.WorkBufferSize);
        }
    }
}
