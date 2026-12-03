using dnSpy.MCP.Scripting.Metadata;
using dnSpy.MCP.Server.Doc;

namespace dnSpy.MCP.Server.Tests {
    /** Unit tests verifying reflected scripting API catalog generation and ApiCatalog search behavior. */
    public sealed class ApiCatalogTests {

        /** Verifies that expected core APIs are generated and every entry has required metadata. */
        [Fact]
        public void Build_GeneratesExpectedCoreEntriesWithCompleteMetadata() {
            var entries = ScriptApiCatalogBuilder.Build();

            Assert.NotEmpty(entries);
            Assert.Contains(entries, e => e.Name == "ctx");
            Assert.Contains(entries, e => e.Name == "ctx.Documents.Open");
            Assert.Contains(entries, e => e.Name == "ctx.Documents.Close");
            Assert.Contains(entries, e => e.Name == "ctx.Documents.ListMethods");
            Assert.Contains(entries, e => e.Name == "ctx.Decompiler.DecompileMethod");

            // Guard against missing metadata or examples when new scripting APIs are added.
            foreach (var entry in entries) {
                Assert.False(string.IsNullOrWhiteSpace(entry.Name));
                Assert.False(string.IsNullOrWhiteSpace(entry.Category));
                Assert.False(string.IsNullOrWhiteSpace(entry.Signature));
                Assert.False(string.IsNullOrWhiteSpace(entry.Description));
                Assert.False(string.IsNullOrWhiteSpace(entry.Example),
                    $"API '{entry.Name}' is missing an Example.");
            }
        }

        /** Verifies that related DTO collection includes both direct and nested DTO schemas. */
        [Fact]
        public void Build_IncludesNestedDtoSchemasForOpenDocument() {
            var entries = ScriptApiCatalogBuilder.Build();
            var openEntry = Assert.Single(entries, e => e.Name == "ctx.Documents.Open");

            Assert.Contains(openEntry.RelatedTypes, dto => dto.TypeName == "OpenDocumentResult");
            Assert.Contains(openEntry.RelatedTypes, dto => dto.TypeName == "DocumentSummary");

            var moduleDto = Assert.Single(openEntry.RelatedTypes, dto => dto.TypeName == "ModuleSummary");
            Assert.Contains(moduleDto.Fields, f => f.Name == "ModuleId" && f.Type == "string");
            Assert.Contains(moduleDto.Fields, f => f.Name == "Mvid" && f.Type == "string");
        }

        /** Verifies exact API name matching and search matching against related DTO field names. */
        [Fact]
        public void Search_FindsExactApiAndMatchesDtoFields() {
            var catalog = new ApiCatalog();

            var exact = catalog.Search("ctx.Documents.ListMethods", limit: 1);
            var entry = Assert.Single(exact);
            Assert.Equal("ctx.Documents.ListMethods", entry.Name);

            var byDtoField = catalog.Search("WasAlreadyOpen", limit: 5);
            Assert.Contains(byDtoField, e => e.Name == "ctx.Documents.Open");
        }

        /** Verifies case-insensitive category filtering when browsing catalog entries. */
        [Fact]
        public void Search_FiltersByCategoryCaseInsensitively() {
            var catalog = new ApiCatalog();

            var results = catalog.Search("", limit: 20, category: "decompiler");

            Assert.NotEmpty(results);
            Assert.All(results, e => Assert.Equal("Decompiler", e.Category));
        }

        /**
         * Verifies that limit values outside the valid 1..50 range throw ArgumentOutOfRangeException.
         * @param invalidLimit Out-of-range limit value to validate.
         */
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(51)]
        public void Search_RejectsOutOfRangeLimit(int invalidLimit) {
            var catalog = new ApiCatalog();

            Assert.Throws<ArgumentOutOfRangeException>(() => catalog.Search("", invalidLimit));
        }
    }
}
