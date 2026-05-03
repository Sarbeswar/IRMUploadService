using IRMUpload.Application.Abstractions;
using IRMUpload.Domain.Events;

namespace IRMUpload.Application.UseCases;

public sealed class UploadDocumentHandler(
    IDocumentSourceClient sourceClient,
    IStorageService storageService,
    IUploadEventPublisher eventPublisher,
    ILogger<UploadDocumentHandler> logger)
{
    public async Task HandleAsync(DocumentUploadCommand command, CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling upload command for {DocumentId}", command.DocumentId);
        var content = await sourceClient.FetchAsync(command.DocumentId, cancellationToken);
        var storagePath = await storageService.UploadAsync(command.DocumentId, content, cancellationToken);

        var uploadedEvent = new DocumentUploadedEvent(command.DocumentId, storagePath, DateTimeOffset.UtcNow, command.CorrelationId);
        await eventPublisher.PublishAsync(uploadedEvent, cancellationToken);
    }
}
