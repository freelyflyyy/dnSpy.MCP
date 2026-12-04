namespace dnSpy.MCP.Protocol.Messages {
    public sealed class PipeError {
        public string Code { get; }
        public string Message { get; }

        public PipeError(string Code, string Message) {
            this.Code = Code ?? String.Empty;
            this.Message = Message ?? String.Empty;
        }
    }
}
