namespace dnSpy.MCP.Domain.Documents {
    /** Summary of a method declared on a managed type. */
    public sealed class MethodSummary {
        public string ModuleId { get; }
        /** Raw metadata token (MethodDef) valid within the owning module. */
        public uint Token { get; }
        public string Name { get; }
        public string Signature { get; }
        /** Indicates whether the method has an IL body. */
        public bool HasBody { get; }

        public MethodSummary(
            string? ModuleId,
            uint Token,
            string? Name,
            string? Signature,
            bool HasBody) {
            this.ModuleId = ModuleId ?? string.Empty;
            this.Token = Token;
            this.Name = Name ?? string.Empty;
            this.Signature = Signature ?? string.Empty;
            this.HasBody = HasBody;
        }
    }
}
