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
    public sealed class AmqpMessageTypeConverter : JsonConverter<AmqpMessageType>
    {
        public override AmqpMessageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string value = reader.GetString();

            return value.ToAmqpMessageType();
        }

        public override void Write(Utf8JsonWriter writer, AmqpMessageType value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToRoutingKey());
        }
    }
}
