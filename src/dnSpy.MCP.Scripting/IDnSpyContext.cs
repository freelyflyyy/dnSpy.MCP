using dnSpy.MCP.Scripting.Apis;
using dnSpy.MCP.Scripting.Metadata;

namespace dnSpy.MCP.Scripting {
    [ScriptApi(
        "Context",
        "Global script entry point (ctx) providing access to workspace documents, decompiler, cancellation, and trace output.",
        Returns = "Exposes Documents, Decompiler, CancellationToken, and Trace(string).",
        Notes = "Use return to produce a JSON-serializable result. Call ctx.CancellationToken.ThrowIfCancellationRequested() in long loops.",
        Example = "return ctx.Documents.ListDocuments();")]
    public interface IDnSpyContext {
        [ScriptApi(
            "Context",
            "Access loaded documents, modules, types, and methods in the current workspace.",
            Returns = "IDocumentApi entry point.",
            Example = "return ctx.Documents.ListDocuments();")]
        IDocumentApi Documents { get; }

        [ScriptApi(
            "Context",
            "Decompile managed methods into C# source code.",
            Returns = "IDecompilerApi entry point.",
            Example = @"return ctx.Decompiler.DecompileMethod(""mod-1"", 0x06000001u);")]
        IDecompilerApi Decompiler { get; }

        [ScriptApi(
            "Context",
            "Cancellation token triggered when script execution is canceled or timed out.",
            Returns = "System.Threading.CancellationToken.",
            Example = "ctx.CancellationToken.ThrowIfCancellationRequested();")]
        CancellationToken CancellationToken { get; }

        [ScriptApi(
            "Context",
            "Record a diagnostic trace line that is returned alongside the script result.",
            Notes = "Useful for inspecting intermediate progress without replacing the return value.",
            Example = @"ctx.Trace(""Scanning types..."");")]
        void Trace(string message);
    }
}
