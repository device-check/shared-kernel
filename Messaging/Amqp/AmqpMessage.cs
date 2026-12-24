using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace shared_kernel.Messaging.Amqp
{
    public sealed record AmqpMessage<T>
    {
        public required Guid Id { get; init; }
        public required AmqpMessageSource Source { get; init; }
        public required AmqpMessageType Type { get; init; }
        public required string SpecVersion { get; init; }
        public string? Subject { get; init; }
        public required DateTimeOffset Time { get; init; }
        public required T Data { get; init; }
    }
}
