namespace IRMUpload.Domain.Events;

public sealed record DocumentUploadCommand(string DocumentId, string CorrelationId);
