using dnSpy.MCP.Logging;
using dnSpy.MCP.Server.Doc;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;

namespace dnSpy.MCP.Server.Tools {
    [McpServerToolType]
    public sealed class ApiTools {
        private readonly ApiCatalog catalog;

        public ApiTools(ApiCatalog catalog) {
            this.catalog = catalog;
        }

        [McpServerTool(
            Name = "search_api",
            ReadOnly = true,
            Destructive = false,
            Idempotent = true,
            OpenWorld = false)]
        [Description(
            "Search the reference for ctx API signatures, examples, and related DTO field schemas. "
            + "This searches API metadata, not live assemblies. "
            + "All whitespace-separated terms must match, case-insensitively. "
            + "Use an API name, DTO field name, or short keyword; omit query to browse.")]
        public string SearchApi(
            [Description(
                "An API name, DTO field, or short English search terms, e.g. ListMethods or ModuleId. "
                + "Omit or pass an empty string to browse.")]
            string query = "",
            [Description("Maximum entries to return (1 to 50, default 5).")]
            int limit = 5,
            [Description("Optional category filter, e.g. Context, Documents, or Decompiler.")]
            string? category = null) {

            var watch = Stopwatch.StartNew();

            try {
                var entries = catalog.Search(query, limit, category);
                var json = JsonSerializer.Serialize(entries);

                watch.Stop();

                Log.I<ApiTools>(
                    "Api.SearchCompleted",
                    "API search completed: category={Category}; limit={Limit}; count={Count}; query={Query}; elapsed={ElapsedMs}ms",
                    category ?? "*", limit, entries.Length, query, watch.ElapsedMilliseconds);

                return json;
            } catch (ArgumentException ex) {
                Log.W<ApiTools>(
                    "Api.SearchRejected",
                    "API search rejected: {Message}; category={Category}; limit={Limit}; query={Query}; elapsed={ElapsedMs}ms",
                    ex.Message, category ?? "*", limit, query, watch.ElapsedMilliseconds);

                throw new McpException($"invalid_request: {ex.Message}");
            } catch (Exception ex) {
                Log.E<ApiTools>(
                    "Api.SearchFailed",
                    ex,
                    "API search failed: category={Category}; limit={Limit}; query={Query}; elapsed={ElapsedMs}ms",
                    category ?? "*", limit, query, watch.ElapsedMilliseconds);

                throw;
            }
        }
    }
}