namespace dnSpy.MCP.Scripting.Models.Documents {
    /** Result of opening a document in the dnSpy workspace. */
    public sealed class OpenDocumentResult {
        public DocumentSummary Document { get; }
        /** Indicates whether the document was already loaded before this call. */
        public bool WasAlreadyOpen { get; }

        public OpenDocumentResult(DocumentSummary Document, bool WasAlreadyOpen) {
            this.Document = Document ?? throw new ArgumentNullException(nameof(Document));
            this.WasAlreadyOpen = WasAlreadyOpen;
        }
    }
}
