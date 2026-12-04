namespace dnSpy.MCP.Protocol.Messages {
    public sealed class PipeResponse {
        public int ProtocolVersion { get; }
        public Guid RequestId { get; }
        public bool IsSuccess { get; }
        public string? PayloadJson { get; }
        public PipeError? Error { get; }

        public PipeResponse(
            int ProtocolVersion,
            Guid RequestId,
            bool IsSuccess,
            string? PayloadJson = null,
            PipeError? Error = null) {
            this.ProtocolVersion = ProtocolVersion;
            this.RequestId = RequestId;
            this.IsSuccess = IsSuccess;
            this.PayloadJson = PayloadJson;
            this.Error = Error;
        }

        public static PipeResponse Success(Guid requestId, string? payloadJson = null) =>
            new PipeResponse(PipeProtocol.Version, requestId, true, payloadJson);

        public static PipeResponse Fail(Guid requestId, string code, string message) {
            if (string.IsNullOrWhiteSpace(code)) {
                throw new ArgumentException("Error code cannot be null or whitespace.", nameof(code));
            }

            return new PipeResponse(
                PipeProtocol.Version,
                requestId,
                IsSuccess: false,
                PayloadJson: null,
                Error: new PipeError(code, message));
        }
    }
}
