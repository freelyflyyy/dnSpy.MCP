using dnSpy.MCP.Scripting.Metadata;

namespace dnSpy.MCP.Scripting.Apis {
    /** Script API for decompiling managed code. */
    public interface IDecompilerApi {
        [ScriptApi(
            "Decompiler",
            "Decompile a specified method into C# source code.",
            Returns = "Decompiled C# source code string.",
            Notes = "Read-only operation; does not execute target code. methodToken comes from ListMethods within the same moduleId.",
            Example = @"return ctx.Decompiler.DecompileMethod(""mod-1"", 0x06000001u);")]
        string DecompileMethod(string moduleId, uint methodToken);
    }
}
