namespace IRMUpload.Application.Abstractions;

public interface IDocumentSourceClient
{
    Task<byte[]> FetchAsync(string documentId, CancellationToken cancellationToken);
}
