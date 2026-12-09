namespace dnSpy.MCP.Protocol.Payloads.Documents {
    public sealed class OpenDocumentRequest {
        public string FilePath { get; }
        public bool SelectInTree { get; }

        public OpenDocumentRequest(
            string? FilePath,
            bool SelectInTree = false) {
            this.FilePath = FilePath ?? string.Empty;

            this.SelectInTree = SelectInTree;
        }
    }
}
