namespace dnSpy.MCP.Protocol.Payloads.Documents {
    public sealed class CloseDocumentRequest {
        public string DocumentId { get; }
        public bool Force { get; }

        public CloseDocumentRequest(
            string? DocumentId,
            bool Force = false) {
            this.DocumentId = DocumentId ?? string.Empty;
            this.Force = Force;
        }
    }
}