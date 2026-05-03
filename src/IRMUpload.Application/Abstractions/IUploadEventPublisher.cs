using IRMUpload.Domain.Events;

namespace IRMUpload.Application.Abstractions;

public interface IUploadEventPublisher
{
    Task PublishAsync(DocumentUploadedEvent uploadEvent, CancellationToken cancellationToken);
}
