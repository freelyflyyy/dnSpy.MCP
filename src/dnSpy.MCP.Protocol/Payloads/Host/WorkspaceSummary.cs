using dnSpy.MCP.Domain.Documents;

namespace dnSpy.MCP.Protocol.Payloads.Host {
    public sealed class WorkspaceSummary {
        public static WorkspaceSummary Empty { get; } = new WorkspaceSummary(
            TotalDocumentCount: 0,
            UserDocumentCount: 0,
            ModifiedDocumentCount: 0,
            ActiveDocumentName: null,
            Documents: Array.Empty<DocumentSummary>(),
            IsTruncated: false);

        public int TotalDocumentCount { get; }
        public int UserDocumentCount { get; }
        public int ModifiedDocumentCount { get; }
        public string? ActiveDocumentName { get; }
        public DocumentSummary[] Documents { get; }
        public bool IsTruncated { get; }

        public WorkspaceSummary(
            int TotalDocumentCount,
            int UserDocumentCount,
            int ModifiedDocumentCount,
            string? ActiveDocumentName,
            DocumentSummary[]? Documents,
            bool IsTruncated) {
            this.TotalDocumentCount = TotalDocumentCount;
            this.UserDocumentCount = UserDocumentCount;
            this.ModifiedDocumentCount = ModifiedDocumentCount;
            this.ActiveDocumentName = string.IsNullOrWhiteSpace(ActiveDocumentName)
                ? null
                : ActiveDocumentName;
            this.Documents = Documents ?? Array.Empty<DocumentSummary>();
            this.IsTruncated = IsTruncated;
        }
    }
}
