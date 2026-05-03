namespace IRMUpload.Domain.Events;

public sealed record DocumentUploadedEvent(string DocumentId, string StoragePath, DateTimeOffset UploadedAtUtc, string CorrelationId);
