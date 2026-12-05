namespace dnSpy.MCP.Protocol.Messages {
    public sealed class PipeRequest {
        public int ProtocolVersion { get; }
        public Guid RequestId { get; }
        public Guid? TargetInstanceId { get; }
        public string Command { get; }
        public string? PayloadJson { get; }

        public PipeRequest(
            int ProtocolVersion,
            Guid RequestId,
            Guid? TargetInstanceId,
            string? Command,
            string? PayloadJson = null) {
            this.ProtocolVersion = ProtocolVersion;
            this.RequestId = RequestId;
            this.TargetInstanceId = TargetInstanceId;
            this.Command = Command ?? string.Empty;
            this.PayloadJson = PayloadJson;
        }

        public static PipeRequest Create(
            string command,
            Guid? targetInstanceId = null,
            string? payloadJson = null) {
            if (string.IsNullOrWhiteSpace(command)) {
                throw new ArgumentException("Command cannot be null or whitespace.", nameof(command));
            }

            return new PipeRequest(
                PipeProtocol.Version,
                Guid.NewGuid(),
                targetInstanceId,
                command,
                payloadJson);
        }
    }
}