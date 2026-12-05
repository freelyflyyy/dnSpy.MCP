namespace dnSpy.MCP.Domain.Documents {
    /** Summary of a managed module belonging to a loaded document. */
    public sealed class ModuleSummary {
        public string ModuleId { get; }
        public string DocumentId { get; }
        public string Name { get; }
        /** Module version identifier (GUID) embedded in metadata. */
        public string Mvid { get; }
        /** Module kind, such as Dll, Console, or Windows. */
        public string Kind { get; }

        public ModuleSummary(
            string? ModuleId,
            string? DocumentId,
            string? Name,
            string? Mvid,
            string? Kind) {
            this.ModuleId = ModuleId ?? string.Empty;
            this.DocumentId = DocumentId ?? string.Empty;
            this.Name = Name ?? string.Empty;
            this.Mvid = Mvid ?? string.Empty;
            this.Kind = Kind ?? string.Empty;
        }
    }
}
