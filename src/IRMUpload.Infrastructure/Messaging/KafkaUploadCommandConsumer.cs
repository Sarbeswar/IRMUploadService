using System.Text.Json;
using Confluent.Kafka;
using IRMUpload.Application.UseCases;
using IRMUpload.Domain.Events;

namespace IRMUpload.Infrastructure.Messaging;

public sealed class KafkaUploadCommandConsumer(
    IConsumer<string, string> consumer,
    UploadDocumentHandler handler,
    ILogger<KafkaUploadCommandConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        consumer.Subscribe("doc.upload.cmd");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                var command = JsonSerializer.Deserialize<DocumentUploadCommand>(result.Message.Value);

                if (command is null)
                {
                    logger.LogWarning("Invalid message consumed from topic doc.upload.cmd");
                    continue;
                }

                await handler.HandleAsync(command, stoppingToken);
                consumer.Commit(result);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while consuming upload command");
            }
        }
    }

    public override void Dispose()
    {
        consumer.Close();
        consumer.Dispose();
        base.Dispose();
    }
}
