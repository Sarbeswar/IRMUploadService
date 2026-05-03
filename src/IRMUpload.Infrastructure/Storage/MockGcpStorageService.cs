using IRMUpload.Application.Abstractions;

namespace IRMUpload.Infrastructure.Storage;

public sealed class MockGcpStorageService(ILogger<MockGcpStorageService> logger) : IStorageService
{
    public Task<string> UploadAsync(string documentId, byte[] content, CancellationToken cancellationToken)
    {
        var path = $"gs://irmupload-mock/{documentId}-{Guid.NewGuid():N}.bin";
        logger.LogInformation("Mock uploaded document {DocumentId} ({Size} bytes) to {Path}", documentId, content.Length, path);
        return Task.FromResult(path);
    }
}
