using IRMUpload.Application.Abstractions;

namespace IRMUpload.Infrastructure.External;

public sealed class IcmpApiClient(HttpClient httpClient) : IDocumentSourceClient
{
    public async Task<byte[]> FetchAsync(string documentId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"documents/{documentId}", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}
