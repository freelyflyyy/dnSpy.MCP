using System.Buffers.Binary;
using System.Text;

namespace dnSpy.MCP.Protocol.Tests {
    public sealed class PipeProtocolTests {
        [Fact]
        public void GetPipeName_FormatsExpectedPipeName() {
            Assert.Equal("dnSpy-Mcp-4213", PipeProtocol.GetPipeName(4213));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void GetPipeName_RejectsNonPositiveProcessId(int processId) {
            Assert.Throws<ArgumentOutOfRangeException>(() => PipeProtocol.GetPipeName(processId));
        }

        [Fact]
        public async Task WriteAndReadMessageAsync_RoundTripsPayload() {
            var expected = Encoding.UTF8.GetBytes("{\"hello\": \"dnSpy\"}");
            using var stream = new MemoryStream();

            await PipeProtocol.WriteMessageAsync(stream, expected, PipeProtocol.MaxRequestSize);
            stream.Position = 0;

            var actual = await PipeProtocol.ReadMessageAsync(stream, PipeProtocol.MaxRequestSize);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(1025)]
        public async Task ReadMessageAsync_RejectsInvalidLengthHeader(int headerLength) {
            var header = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(header, headerLength);
            using var stream = new MemoryStream(header);

            await Assert.ThrowsAsync<InvalidDataException>(
                () => PipeProtocol.ReadMessageAsync(stream, 1024));
        }

        [Fact]
        public async Task ReadMessageAsync_ThrowsEndOfStream_WhenPayloadIsTruncated() {
            var header = new byte[6];
            BinaryPrimitives.WriteInt32LittleEndian(header, 100);
            using var stream = new MemoryStream(header);

            await Assert.ThrowsAsync<EndOfStreamException>(
                () => PipeProtocol.ReadMessageAsync(stream, 1024));
        }

        [Fact]
        public async Task WriteMessageAsync_RejectsEmptyOrOversizedPayload() {
            using var stream = new MemoryStream();
            await Assert.ThrowsAsync<InvalidDataException>(
                () => PipeProtocol.WriteMessageAsync(stream, Array.Empty<byte>(), 64));

            await Assert.ThrowsAsync<InvalidDataException>(
                () => PipeProtocol.WriteMessageAsync(stream, new byte[65], 64));
        }
    }
}
