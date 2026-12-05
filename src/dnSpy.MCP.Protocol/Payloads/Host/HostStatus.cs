namespace dnSpy.MCP.Protocol.Payloads.Host {
    public sealed class HostStatus {
        public static HostStatus Empty { get; } = new HostStatus(false, null, WorkspaceSummary.Empty);
        public bool IsBusy { get; }
        public Guid? ActiveRequestId { get; }
        public WorkspaceSummary Workspace { get; }

        public HostStatus(
            bool IsBusy,
            Guid? ActiveRequestId,
            WorkspaceSummary? Workspace) {
            this.IsBusy = IsBusy;
            this.ActiveRequestId = ActiveRequestId;
            this.Workspace = Workspace ?? WorkspaceSummary.Empty;
        }
    }
}