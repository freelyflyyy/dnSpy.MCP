using dnSpy.MCP.Scripting.Metadata;

namespace dnSpy.MCP.Server.Doc {
    /** Provides an in-memory searchable catalog of scripting API entries built from dnSpy.MCP.Scripting metadata. */
    public sealed class ApiCatalog {
        private readonly ScriptApiEntry[] entries;

        /** Initializes the catalog using reflected scripting API metadata. */
        public ApiCatalog() {
            entries = ScriptApiCatalogBuilder.Build();
        }

        /**
         * Searches catalog entries matching all whitespace-separated query terms and an optional category filter.
         * @param query Search query terms, or an empty string to browse all entries.
         * @param limit Maximum number of entries to return (1 to 50).
         * @param category Optional case-insensitive category filter.
         * @return Matching catalog entries ordered by name relevance, then alphabetically.
         */
        public ScriptApiEntry[] Search(string query, int limit, string? category = null) {
            ArgumentNullException.ThrowIfNull(query);

            if (limit < 1 || limit > 50) {
                throw new ArgumentOutOfRangeException(nameof(limit), "limit must be between 1 and 50.");
            }

            // Split query into non-empty trimmed terms for case-insensitive all-terms matching.
            var terms = query.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // Apply optional category filter before term matching.
            IEnumerable<ScriptApiEntry> candidates = entries;

            if (!string.IsNullOrWhiteSpace(category)) {
                var targetCategory = category.Trim();
                candidates = candidates.Where(entry =>
                    string.Equals(entry.Category, targetCategory, StringComparison.OrdinalIgnoreCase));
            }

            // Rank entries by how many terms match the API name, then alphabetically.
            return candidates
                .Select(entry => new {
                    Entry = entry,
                    Text = BuildSearchText(entry)
                })
                .Where(item =>
                    terms.All(term => item.Text.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(item => terms.Count(term =>
                    item.Entry.Name.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ThenBy(item => item.Entry.Name, StringComparer.OrdinalIgnoreCase)
                .Take(limit)
                .Select(item => item.Entry)
                .ToArray();
        }

        /** Builds the combined searchable text for an API entry, including its related DTO schemas. */
        private static string BuildSearchText(ScriptApiEntry entry) {
            var relatedText = string.Join(
                "\n", entry.RelatedTypes.Select(dto =>
                    dto.TypeName + " " + string.Join(" ", dto.Fields.Select(f => $"{f.Type} {f.Name}"))));

            return string.Join(
                "\n",
                entry.Name,
                entry.Category,
                entry.Signature,
                entry.Description,
                entry.Returns,
                entry.Notes,
                entry.Example,
                relatedText);
        }
    }
}
