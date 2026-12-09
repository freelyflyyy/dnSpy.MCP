namespace dnSpy.MCP.Protocol.Payloads.Documents {
    public sealed class CloseDocumentResponse {
        public string DocumentId { get; }
        public bool Closed { get; }

        public CloseDocumentResponse(string? DocumentId, bool Closed) {
            this.DocumentId = DocumentId ?? string.Empty;
            this.Closed = Closed;
        }
    }
}