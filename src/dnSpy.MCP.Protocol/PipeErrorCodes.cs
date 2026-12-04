namespace dnSpy.MCP.Protocol {
    public static class PipeErrorCodes {
        // Protocol & envelope errors
        public const string InvalidRequest = "invalid_request";
        public const string IncompatibleProtocol = "incompatible_protocol";
        public const string UnknownCommand = "unknown_command";
        public const string InstanceMismatch = "instance_mismatch";
        public const string ResponseTooLarge = "response_too_large";

        // Host & execution errors
        public const string HostError = "host_error";
        public const string HostBusy = "host_busy";
        public const string ExecutionCanceled = "execution_canceled";

        // Document lifecycle errors
        public const string DocumentNotFound = "document_not_found";
        public const string InvalidDocument = "invalid_document";
        public const string DocumentModified = "document_modified";
    }
}
