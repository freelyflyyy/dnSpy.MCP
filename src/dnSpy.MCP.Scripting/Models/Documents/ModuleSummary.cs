namespace dnSpy.MCP.Scripting.Models.Documents {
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
            string ModuleId,
            string DocumentId,
            string Name,
            string Mvid,
            string Kind) {

            this.ModuleId = ModuleId ?? throw new ArgumentNullException(nameof(ModuleId));
            this.DocumentId = DocumentId ?? throw new ArgumentNullException(nameof(DocumentId));
            this.Name = Name ?? throw new ArgumentNullException(nameof(Name));
            this.Mvid = Mvid ?? throw new ArgumentNullException(nameof(Mvid));
            this.Kind = Kind ?? throw new ArgumentNullException(nameof(Kind));
        }
    }
}
