namespace IRMUpload.Application.Abstractions;

public interface IStorageService
{
    Task<string> UploadAsync(string documentId, byte[] content, CancellationToken cancellationToken);
}
