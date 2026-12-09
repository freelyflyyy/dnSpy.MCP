using dnSpy.MCP.Domain.Documents;

namespace dnSpy.MCP.Protocol.Payloads.Documents {
    public sealed class OpenDocumentResponse {
        public DocumentSummary Document { get; }
        public bool WasAlreadyOpen { get; }

        public OpenDocumentResponse(DocumentSummary Document, bool WasAlreadyOpen) {
            this.Document = Document ?? throw new ArgumentNullException(nameof(Document));
            this.WasAlreadyOpen = WasAlreadyOpen;
        }
    }
}
