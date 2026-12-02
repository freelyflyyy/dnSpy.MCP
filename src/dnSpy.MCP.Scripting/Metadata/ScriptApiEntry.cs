namespace dnSpy.MCP.Scripting.Metadata {
    /** Catalog entry describing a single scripting API symbol and its related DTO schemas. */
    public sealed class ScriptApiEntry {
        public string Name { get; }
        public string Category { get; }
        public string Signature { get; }
        public string Description { get; }
        public string Returns { get; }
        public string Notes { get; }
        public string Example { get; }
        /** Schemas of custom DTO types referenced by this API's parameters or return value. */
        public ScriptDtoSchema[] RelatedTypes { get; }

        public ScriptApiEntry(
            string Name,
            string Category,
            string Signature,
            string Description,
            string Returns,
            string Notes,
            string Example,
            ScriptDtoSchema[] RelatedTypes) {
            this.Name = Name ?? throw new ArgumentNullException(nameof(Name));
            this.Category = Category ?? throw new ArgumentNullException(nameof(Category));
            this.Signature = Signature ?? throw new ArgumentNullException(nameof(Signature));
            this.Description = Description ?? throw new ArgumentNullException(nameof(Description));
            this.Returns = Returns ?? string.Empty;
            this.Notes = Notes ?? string.Empty;
            this.Example = Example ?? string.Empty;
            this.RelatedTypes = RelatedTypes ?? Array.Empty<ScriptDtoSchema>();
        }
    }
}
