using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared_kernel.Events
{
    public sealed record Message<T>
    {
        public required string Id { get; init; }
        public required string Source { get; init; }
        public required string Type { get; init; }
        public required string SpecVersion { get; init; }
        public string? Subject { get; init; }
        public required DateTimeOffset Time { get; init; }
        public required T Data { get; set; }

        public Message(Guid id, AmqpMessageSource source, )
        {

        }
    }
}
