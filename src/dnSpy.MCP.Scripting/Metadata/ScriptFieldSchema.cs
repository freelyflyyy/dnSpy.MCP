namespace dnSpy.MCP.Scripting.Metadata {
    /** Describes a single public property on a scripting DTO. */
    public sealed class ScriptFieldSchema {
        public string Name { get; }
        public string Type { get; }

        public ScriptFieldSchema(string Name, string Type) {
            this.Name = Name ?? throw new ArgumentNullException(nameof(Name));
            this.Type = Type ?? throw new ArgumentNullException(nameof(Type));
        }
    }
}
