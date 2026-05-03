using System.Text.Json;
using Confluent.Kafka;
using IRMUpload.Application.Abstractions;
using IRMUpload.Domain.Events;

namespace IRMUpload.Infrastructure.Messaging;

public sealed class KafkaUploadEventPublisher(IProducer<string, string> producer) : IUploadEventPublisher
{
    private const string Topic = "doc.uploaded.evt";

    public async Task PublishAsync(DocumentUploadedEvent uploadEvent, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(uploadEvent);
        await producer.ProduceAsync(Topic, new Message<string, string>
        {
            Key = uploadEvent.DocumentId,
            Value = payload
        }, cancellationToken);
    }
}
