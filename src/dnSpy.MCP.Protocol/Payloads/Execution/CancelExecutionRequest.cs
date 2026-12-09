namespace dnSpy.MCP.Protocol.Payloads.Execution {
    public sealed class CancelExecutionRequest {
        public Guid? TargetRequestId { get; }

        public CancelExecutionRequest(Guid? TargetRequestId = null) {
            this.TargetRequestId = TargetRequestId;
        }
    }
}