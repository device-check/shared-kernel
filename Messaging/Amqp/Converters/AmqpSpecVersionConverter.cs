using shared_kernel.Extensions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace shared_kernel.Messaging.Amqp.Converters
{
    public sealed class AmqpSpecVersionConverter : JsonConverter<AmqpSpecVersion>
    {
        public override AmqpSpecVersion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string value = reader.GetString();

            return value.ToAmqpSpecVersion();
        }

        public override void Write(Utf8JsonWriter writer, AmqpSpecVersion value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToIdentifier());
        }
    }
}
