namespace dnSpy.MCP.Protocol.Payloads.Execution {
    public sealed class ExecuteScriptError {
        public string Code { get; }
        public string Message { get; }
        public string[]? Diagnostics { get; }

        public ExecuteScriptError(
            string? Code,
            string? Message,
            string[]? Diagnostics) {
            this.Code = Code ?? string.Empty;
            this.Message = Message ?? string.Empty;
            this.Diagnostics = Diagnostics ?? Array.Empty<string>();
        }
    }
}
