namespace dnSpy.MCP.Protocol.Payloads.Host {
    public sealed class HostInfo {
        public int ProcessId { get; }
        public Guid InstanceId { get; }
        public string HostRuntime { get; }
        public string PluginVersion { get; }
        public string WindowTitle { get; }
        public string[] SupportedCommands { get; }
        public HostStatus Status { get; }

        public HostInfo(
            int ProcessId,
            Guid InstanceId,
            string? HostRuntime,
            string? PluginVersion,
            string? WindowTitle,
            string[]? SupportedCommands,
            HostStatus? Status) {
            this.ProcessId = ProcessId;
            this.InstanceId = InstanceId;
            this.HostRuntime = HostRuntime ?? string.Empty;
            this.PluginVersion = PluginVersion ?? string.Empty;
            this.WindowTitle = WindowTitle ?? string.Empty;
            this.SupportedCommands = SupportedCommands ?? Array.Empty<string>();
            this.Status = Status ?? HostStatus.Empty;
        }
    }
}
