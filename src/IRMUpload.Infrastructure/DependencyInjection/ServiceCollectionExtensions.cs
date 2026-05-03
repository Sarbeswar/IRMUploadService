using Confluent.Kafka;
using IRMUpload.Application.Abstractions;
using IRMUpload.Application.UseCases;
using IRMUpload.Infrastructure.External;
using IRMUpload.Infrastructure.Messaging;
using IRMUpload.Infrastructure.Storage;
using Polly;
using Polly.Extensions.Http;

namespace IRMUpload.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<IDocumentSourceClient, IcmpApiClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["IcmpApi:BaseUrl"] ?? "https://icmpapi.local/");
        }).AddPolicyHandler(HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));

        var bootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";

        services.AddSingleton<IConsumer<string, string>>(_ =>
            new ConsumerBuilder<string, string>(new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = configuration["Kafka:GroupId"] ?? "irmupload-service",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false
            }).Build());

        services.AddSingleton<IProducer<string, string>>(_ =>
            new ProducerBuilder<string, string>(new ProducerConfig
            {
                BootstrapServers = bootstrapServers
            }).Build());

        services.AddSingleton<IStorageService, MockGcpStorageService>();
        services.AddSingleton<IUploadEventPublisher, KafkaUploadEventPublisher>();
        services.AddTransient<UploadDocumentHandler>();
        services.AddHostedService<KafkaUploadCommandConsumer>();

        return services;
    }
}
