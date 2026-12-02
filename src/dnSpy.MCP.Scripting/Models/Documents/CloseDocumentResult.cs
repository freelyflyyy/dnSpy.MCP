namespace dnSpy.MCP.Scripting.Models.Documents {
    /** Result of closing a document in the dnSpy workspace. */
    public sealed class CloseDocumentResult {
        public string DocumentId { get; }
        public bool Closed { get; }

        public CloseDocumentResult(string DocumentId, bool Closed) {
            this.DocumentId = DocumentId ?? throw new ArgumentNullException(nameof(DocumentId));
            this.Closed = Closed;
        }
    }
}
