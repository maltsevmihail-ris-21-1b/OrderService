using Confluent.Kafka;

namespace OrderService.WebApi
{
    public class ProducerService(IConfiguration _configuration)
    {
        public async Task ProduceAsync(string message, CancellationToken ct)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = _configuration["ProducerService:BootstrapServer"]
            };

            using (var producer = new ProducerBuilder<Null, string>(config).Build())
            {
                var result = await producer.ProduceAsync("notification-topic", new Message<Null, string> { Value = message }, ct);
            }
        }
    }
}
