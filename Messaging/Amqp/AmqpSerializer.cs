using shared_kernel.Messaging.Amqp.Converters;
using System.Text.Json;

namespace shared_kernel.Messaging.Amqp
{
    public static class AmqpSerializer
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters =
            {
                new AmqpMessageSourceConverter(),
                new AmqpMessageTypeConverter(),
                new AmqpSpecVersionConverter()
            }
        };

        public static byte[] Serialize<T>(AmqpMessage<T> message)
        {
            return JsonSerializer.SerializeToUtf8Bytes(message, _options);
        }

        public static AmqpMessage<T> Deserialize<T>(byte[] message)
        {
            return JsonSerializer.Deserialize<AmqpMessage<T>>(message, _options);
        }

    }
}
