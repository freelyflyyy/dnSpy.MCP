namespace dnSpy.MCP.Protocol.Payloads.Execution {
    public sealed class ExecuteScriptResponse {
        public bool IsSuccess { get; }
        public string? ValueJson { get; }
        public string[] Traces { get; }
        public bool IsTruncated { get; }
        public long ElapsedMs { get; }
        public ExecuteScriptError? Error { get; }

        public ExecuteScriptResponse(
            bool IsSuccess,
            string? ValueJson = null,
            string[]? Traces = null,
            bool IsTruncated = false,
            long ElapsedMs = 0,
            ExecuteScriptError? Error = null) {
            this.IsSuccess = IsSuccess;
            this.ValueJson = ValueJson;
            this.Traces = Traces ?? Array.Empty<string>();
            this.IsTruncated = IsTruncated;
            this.ElapsedMs = ElapsedMs;
            this.Error = Error;
        }

        public static ExecuteScriptResponse Success(
            string? ValueJson = null,
            string[]? Traces = null,
            bool IsTruncated = false,
            long ElapsedMs = 0) =>
            new ExecuteScriptResponse(true, ValueJson, Traces, IsTruncated, ElapsedMs);

        public static ExecuteScriptResponse Fail(
            string Code,
            string Message,
            string[]? Diagnostics = null,
            string[]? Traces = null,
            long ElapsedMs = 0) {
            if (string.IsNullOrWhiteSpace(Code)) {
                throw new ArgumentException("Error code cannot be null or whitespace", nameof(Code));
            }

            return new ExecuteScriptResponse(
                IsSuccess: false,
                ValueJson: null,
                Traces: Traces ?? Array.Empty<string>(),
                IsTruncated: false,
                ElapsedMs: ElapsedMs,
                Error: new ExecuteScriptError(Code, Message, Diagnostics));
        }
    }
}