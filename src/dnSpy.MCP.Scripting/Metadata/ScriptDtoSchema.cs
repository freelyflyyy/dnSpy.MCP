namespace dnSpy.MCP.Scripting.Metadata {
    /** Describes the public property layout of a scripting DTO type. */
    public sealed class ScriptDtoSchema {
        public string TypeName { get; }
        public ScriptFieldSchema[] Fields { get; }

        public ScriptDtoSchema(string TypeName, ScriptFieldSchema[] Fields) {
            this.TypeName = TypeName ?? throw new ArgumentNullException(nameof(TypeName));
            this.Fields = Fields ?? Array.Empty<ScriptFieldSchema>();
        }
    }
}
