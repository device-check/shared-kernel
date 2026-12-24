using shared_kernel.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace shared_kernel.Messaging.Amqp.Converters
{
    public sealed class AmqpMessageSourceConverter : JsonConverter<AmqpMessageSource>
    {
        public override AmqpMessageSource Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string value = reader.GetString();

            return value.ToAmqpMessageSource();
        }

        public override void Write(Utf8JsonWriter writer, AmqpMessageSource value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToRoutingKey());
        }
    }
}
