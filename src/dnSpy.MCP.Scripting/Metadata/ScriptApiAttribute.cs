namespace dnSpy.MCP.Scripting.Metadata {
    /** Annotates a scripting API interface, property, or method for automatic catalog generation. */
    [AttributeUsage(
        AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Interface,
        Inherited = false,
        AllowMultiple = false)]
    public sealed class ScriptApiAttribute : Attribute {
        public string Category { get; }
        public string Description { get; }
        public string? Returns { get; set; }
        public string? Notes { get; set; }
        public string? Example { get; set; }

        public ScriptApiAttribute(string Category, string Description) {
            if (string.IsNullOrWhiteSpace(Category)) {
                throw new ArgumentException("Category cannot be null or whitespace.", nameof(Category));
            }

            if (string.IsNullOrWhiteSpace(Description)) {
                throw new ArgumentException("Description cannot be null or whitespace.", nameof(Description));
            }

            this.Category = Category;
            this.Description = Description;
        }
    }
}