using dnSpy.MCP.Scripting.Metadata;
using dnSpy.MCP.Scripting.Models.Documents;

namespace dnSpy.MCP.Scripting.Apis {
    /** Script API for managing loaded documents and inspecting their metadata. */
    public interface IDocumentApi {
        [ScriptApi(
            "Documents",
            "Open a .NET assembly file into the dnSpy workspace. Idempotent if the file is already loaded.",
            Returns = "OpenDocumentResult with Document and WasAlreadyOpen.",
            Notes = "Pass an existing local file path. If already loaded, returns the existing DocumentId without duplicating it.",
            Example = @"return ctx.Documents.Open(@""C:\path\Example.dll"");")]
        OpenDocumentResult Open(string filePath, bool selectInTree = false);

        [ScriptApi(
            "Documents",
            "Close a loaded document from the dnSpy workspace by DocumentId.",
            Returns = "CloseDocumentResult with DocumentId and Closed.",
            Notes = "Rejects closing a modified document unless force is true. Prefer leaving documents open if WasAlreadyOpen was true.",
            Example = @"return ctx.Documents.Close(""doc-1"");")]
        CloseDocumentResult Close(string documentId, bool force = false);

        [ScriptApi(
            "Documents",
            "List top-level .NET documents currently loaded in dnSpy.",
            Returns = "DocumentSummary[] with DocumentId, FilePath, AssemblyFullName, IsAutoLoaded, IsModified, and Modules.",
            Notes = "Use DocumentId and ModuleId from this result in subsequent API calls.",
            Example = "return ctx.Documents.ListDocuments();")]
        DocumentSummary[] ListDocuments();

        [ScriptApi(
            "Documents",
            "Get a single loaded document by its DocumentId.",
            Returns = "DocumentSummary for the specified document.",
            Example = @"return ctx.Documents.GetDocument(""doc-1"");")]
        DocumentSummary GetDocument(string documentId);

        [ScriptApi(
            "Documents",
            "Find a loaded document by its local file path (case-insensitive).",
            Returns = "Matching DocumentSummary, or null if not currently loaded.",
            Example = @"return ctx.Documents.FindDocumentByPath(@""C:\path\Example.dll"");")]
        DocumentSummary? FindDocumentByPath(string filePath);

        [ScriptApi(
            "Documents",
            "List modules belonging to a loaded document.",
            Returns = "ModuleSummary[] with ModuleId, DocumentId, Name, Mvid, and Kind.",
            Example = @"return ctx.Documents.ListModules(""doc-1"");")]
        ModuleSummary[] ListModules(string documentId);

        [ScriptApi(
            "Documents",
            "List types in a module with offset/limit pagination.",
            Returns = "TypeSummary[] with ModuleId, ModuleName, Token, FullName, Kind, and MethodCount.",
            Notes = "Includes nested types and skips <Module>. limit must be > 0 and offset must be >= 0.",
            Example = @"return ctx.Documents.ListTypes(""mod-1"", limit: 100, offset: 0);")]
        TypeSummary[] ListTypes(string moduleId, int limit = 100, int offset = 0);

        [ScriptApi(
            "Documents",
            "List methods directly declared on a type with offset/limit pagination.",
            Returns = "MethodSummary[] with ModuleId, Token, Name, Signature, and HasBody.",
            Notes = "typeToken must be a valid TypeDef token from ListTypes within the same moduleId.",
            Example = @"return ctx.Documents.ListMethods(""mod-1"", 0x02000002u, limit: 100, offset: 0);")]
        MethodSummary[] ListMethods(string moduleId, uint typeToken, int limit = 100, int offset = 0);
    }
}
