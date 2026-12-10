using dnSpy.MCP.Domain.Documents;
using dnSpy.MCP.Protocol.Messages;
using dnSpy.MCP.Protocol.Payloads.Documents;
using dnSpy.MCP.Protocol.Payloads.Host;
using dnSpy.MCP.Protocol.Payloads.Execution;
using System.Text.Json;

namespace dnSpy.MCP.Protocol.Tests {
    public sealed class PipeMessageTests {
        [Fact]
        public void PipeRequest_Create_SetsVersionAndRoundTrips() {
            var instanceId = Guid.NewGuid();
            var payload = JsonSerializer.Serialize(new OpenDocumentRequest(@"C:\App\PXWiFi.dll", SelectInTree: true));
            var request = PipeRequest.Create(PipeCommands.OpenDocument, instanceId, payload);

            Assert.Equal(PipeProtocol.Version, request.ProtocolVersion);
            Assert.NotEqual(Guid.Empty, request.RequestId);

            var json = JsonSerializer.Serialize(request);
            var restored = JsonSerializer.Deserialize<PipeRequest>(json);

            Assert.NotNull(restored);
            Assert.Equal(request.RequestId, restored!.RequestId);
            Assert.Equal(instanceId, restored.TargetInstanceId);
            Assert.Equal(PipeCommands.OpenDocument, restored.Command);
            Assert.Equal(payload, restored.PayloadJson);
        }

        [Fact]
        public void PipeResponse_SuccessAndFail_RoundTripCorrectly() {
            var requestId = Guid.NewGuid();

            var ok = PipeResponse.Success(requestId, "{\"ok\":true}");
            var restored = JsonSerializer.Deserialize<PipeResponse>(JsonSerializer.Serialize(ok));

            Assert.True(restored!.IsSuccess);
            Assert.Equal("{\"ok\":true}", restored.PayloadJson);
            Assert.Null(restored.Error);

            var fail = PipeResponse.Fail(requestId, PipeErrorCodes.DocumentModified, "Unsaved patches exist.");
            var failRestored = JsonSerializer.Deserialize<PipeResponse>(JsonSerializer.Serialize(fail))!;
            Assert.False(failRestored.IsSuccess);
            Assert.Null(failRestored.PayloadJson);
            Assert.NotNull(failRestored.Error);
            Assert.Equal(PipeErrorCodes.DocumentModified, failRestored.Error!.Code);
            Assert.Equal("Unsaved patches exist.", failRestored.Error.Message);
        }

        [Fact]
        public void HostInfo_CompositionRoundTrip_PreservesStatusWorkspaceAndDocuments() {
            var module = new ModuleSummary("mod-1", "doc-1", "PXWiFi.dll", "11111111-2222-3333-4444-555555555555", "Dll");
            var doc = new DocumentSummary("doc-1", @"C:\Program Files\PXWiFi\PXWiFi.dll", "PXWiFi, Version=1.0.0.0", false, false, [module]);
            var workspace = new WorkspaceInfo(12, 1, 0, "PXWiFi.dll", [doc], IsTruncated: false);
            var status = new HostStatus(IsBusy: true, ActiveRequestId: Guid.NewGuid(), Workspace: workspace);
            var host = new HostInfo(
                ProcessId: 10420,
                InstanceId: Guid.NewGuid(),
                HostRuntime: ".NET 10.0.0",
                PluginVersion: "0.3.0",
                WindowTitle: "dnSpy v6.6.0 (.NET) - PXWiFi.dll",
                SupportedCommands: [PipeCommands.Hello, PipeCommands.Status, PipeCommands.OpenDocument],
                Status: status);

            var json = JsonSerializer.Serialize(host);

            // Static Empty singletons must not leak into wire JSON.
            Assert.DoesNotContain("\"Empty\"", json);

            var restored = JsonSerializer.Deserialize<HostInfo>(json)!;
            Assert.Equal(10420, restored.ProcessId);
            Assert.Equal("dnSpy v6.6.0 (.NET) - PXWiFi.dll", restored.WindowTitle);
            Assert.True(restored.Status.IsBusy);
            Assert.Equal(status.ActiveRequestId, restored.Status.ActiveRequestId);
            Assert.Equal("PXWiFi.dll", restored.Status.Workspace.ActiveDocumentName);

            var restoredDoc = Assert.Single(restored.Status.Workspace.Documents);
            Assert.Equal("doc-1", restoredDoc.DocumentId);
            Assert.Equal(@"C:\Program Files\PXWiFi\PXWiFi.dll", restoredDoc.FilePath);
            var restoredMod = Assert.Single(restoredDoc.Modules);
            Assert.Equal("mod-1", restoredMod.ModuleId);
        }

        [Fact]
        public void ExecuteScriptResponse_SuccessAndFail_RoundTripCorrectly() {
            var ok = ExecuteScriptResponse.Success("{\"count\":3}", ["step 1", "step 2"], IsTruncated: false, ElapsedMs: 42);
            var okRestored = JsonSerializer.Deserialize<ExecuteScriptResponse>(JsonSerializer.Serialize(ok))!;
            Assert.True(okRestored.IsSuccess);
            Assert.Equal("{\"count\":3}", okRestored.ValueJson);
            Assert.Equal(2, okRestored.Traces.Length);
            Assert.Equal(42, okRestored.ElapsedMs);
            Assert.Null(okRestored.Error);

            var fail = ExecuteScriptResponse.Fail("compilation_error", "Syntax error", ["(1,1): CS1002"], ["before fail"], 15);
            var failRestored = JsonSerializer.Deserialize<ExecuteScriptResponse>(JsonSerializer.Serialize(fail))!;
            Assert.False(failRestored.IsSuccess);
            Assert.NotNull(failRestored.Error);
            Assert.Equal("compilation_error", failRestored.Error!.Code);
            Assert.Single(failRestored.Error.Diagnostics);
            Assert.Single(failRestored.Traces);
        }

        [Fact]
        public void Deserialization_EmptyJsonNormalizesGracefully() {
            var request = JsonSerializer.Deserialize<PipeRequest>("{}")!;
            Assert.Equal(string.Empty, request.Command);

            var host = JsonSerializer.Deserialize<HostInfo>("{}")!;
            Assert.NotNull(host.Status);
            Assert.NotNull(host.Status.Workspace);
            Assert.Empty(host.Status.Workspace.Documents);
            Assert.Empty(host.SupportedCommands);

            var result = JsonSerializer.Deserialize<ExecuteScriptResponse>("{}")!;
            Assert.False(result.IsSuccess);
            Assert.Empty(result.Traces);
        }
    }
}
