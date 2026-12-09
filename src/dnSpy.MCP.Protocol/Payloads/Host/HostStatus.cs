namespace dnSpy.MCP.Protocol.Payloads.Host {
    public sealed class HostStatus {
        public static HostStatus Empty { get; } = new HostStatus(false, null, WorkspaceInfo.Empty);
        public bool IsBusy { get; }
        public Guid? ActiveRequestId { get; }
        public WorkspaceInfo Workspace { get; }

        public HostStatus(
            bool IsBusy,
            Guid? ActiveRequestId,
            WorkspaceInfo? Workspace) {
            this.IsBusy = IsBusy;
            this.ActiveRequestId = ActiveRequestId;
            this.Workspace = Workspace ?? WorkspaceInfo.Empty;
        }
    }
}