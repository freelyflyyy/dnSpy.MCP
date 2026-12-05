namespace dnSpy.MCP.Domain.Documents {
    /** Summary of a managed type defined in a module. */
    public sealed class TypeSummary {
        public string ModuleId { get; }
        public string ModuleName { get; }
        /** Raw metadata token (TypeDef) valid within the owning module. */
        public uint Token { get; }
        public string FullName { get; }
        /** Type kind, such as class, struct, interface, enum, or delegate. */
        public string Kind { get; }
        public int MethodCount { get; }

        public TypeSummary(
            string? ModuleId,
            string? ModuleName,
            uint Token,
            string? FullName,
            string? Kind,
            int MethodCount) {
            this.ModuleId = ModuleId ?? string.Empty;
            this.ModuleName = ModuleName ?? string.Empty;
            this.Token = Token;
            this.FullName = FullName ?? string.Empty;
            this.Kind = Kind ?? string.Empty;
            this.MethodCount = MethodCount;
        }
    }
}
