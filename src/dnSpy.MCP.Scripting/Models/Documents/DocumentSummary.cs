namespace dnSpy.MCP.Scripting.Models.Documents {
    /** Summary of a top-level .NET document loaded in the dnSpy workspace. */
    public sealed class DocumentSummary {
        public string DocumentId { get; }
        public string FilePath { get; }
        public string AssemblyFullName { get; }
        /** Indicates whether the document was auto-loaded as a dependency. */
        public bool IsAutoLoaded { get; }
        /** Indicates whether the document has unsaved in-memory modifications. */
        public bool IsModified { get; }
        public ModuleSummary[] Modules { get; }

        public DocumentSummary(
            string DocumentId,
            string FilePath,
            string AssemblyFullName,
            bool IsAutoLoaded,
            bool IsModified,
            ModuleSummary[] Modules) {
            this.DocumentId = DocumentId ?? throw new ArgumentNullException(nameof(DocumentId));
            this.FilePath = FilePath ?? string.Empty;
            this.AssemblyFullName = AssemblyFullName ?? string.Empty;
            this.IsAutoLoaded = IsAutoLoaded;
            this.IsModified = IsModified;
            this.Modules = Modules ?? Array.Empty<ModuleSummary>();
        }
    }
}
