using Xunit;

namespace GTASaveData.Core.Tests
{
    public class TestSerializationParams
    {
        [Fact]
        public void SerializationParams_CopyConstructor()
        {
            SerializationParams p = new SerializationParams
            {
                BigEndian = true,
                PaddingType = PaddingScheme.Pattern,
                PaddingBytes = new byte[] { 1, 2, 3, 4 },
                FileLayout = new FileLayout("TestLayout"),
            };

            SerializationParams copy = new SerializationParams(p);

            Assert.Equal(p.BigEndian, copy.BigEndian);
            Assert.Equal(p.PaddingType, copy.PaddingType);
            Assert.Equal(p.PaddingBytes, copy.PaddingBytes);
            Assert.Equal(p.FileLayout, copy.FileLayout);
        }

        [Fact]
        public void SerializationParams_PaddingBytesIsDeepCopied()
        {
            SerializationParams p = new SerializationParams { PaddingBytes = new byte[] { 1, 2, 3 } };

            SerializationParams copy = new SerializationParams(p);
            copy.PaddingBytes[0] = 99;

            Assert.Equal(1, p.PaddingBytes[0]);
        }

        [Fact]
        public void SerializationParamsGTA3VC_CopyConstructor()
        {
            SerializationParamsGTA3VC p = new SerializationParamsGTA3VC
            {
                BigEndian = true,
                PaddingType = PaddingScheme.Zero,
                PaddingBytes = new byte[] { 5, 6 },
                FileLayout = new FileLayout("TestLayout"),
                WorkBufferSize = 12345,
            };

            SerializationParamsGTA3VC copy = new SerializationParamsGTA3VC(p);

            Assert.Equal(p.BigEndian, copy.BigEndian);
            Assert.Equal(p.PaddingType, copy.PaddingType);
            Assert.Equal(p.PaddingBytes, copy.PaddingBytes);
            Assert.Equal(p.FileLayout, copy.FileLayout);
            Assert.Equal(p.WorkBufferSize, copy.WorkBufferSize);
        }
    }
}
