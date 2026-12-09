namespace dnSpy.MCP.Protocol.Payloads.Execution {
    public sealed class CancelExecutionResponse {
        public Guid? ActiveRequestId { get; }
        public bool Canceled { get; }

        public CancelExecutionResponse(Guid? ActiveRequestId, bool Canceled) {
            this.ActiveRequestId = ActiveRequestId;
            this.Canceled = Canceled;
        }
    }
}