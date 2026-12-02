namespace dnSpy.MCP.Scripting.Models.Documents {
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
            string ModuleId,
            string ModuleName,
            uint Token,
            string FullName,
            string Kind,
            int MethodCount) {
            this.ModuleId = ModuleId ?? throw new ArgumentNullException(nameof(ModuleId));
            this.ModuleName = ModuleName ?? throw new ArgumentNullException(nameof(ModuleName));
            this.Token = Token;
            this.FullName = FullName ?? throw new ArgumentNullException(nameof(FullName));
            this.Kind = Kind ?? throw new ArgumentNullException(nameof(Kind));
            this.MethodCount = MethodCount;
        }
    }
}
