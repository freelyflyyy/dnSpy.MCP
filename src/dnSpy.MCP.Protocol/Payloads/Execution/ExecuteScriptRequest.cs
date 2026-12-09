namespace dnSpy.MCP.Protocol.Payloads.Execution {
    public sealed class ExecuteScriptRequest {
        public string Code { get; }
        public int? MaxOutputChars { get; }

        public ExecuteScriptRequest(
            string? Code,
            int? MaxOutputChars = null) {
            this.Code = Code ?? string.Empty;
            this.MaxOutputChars = MaxOutputChars;
        }
    }
}
