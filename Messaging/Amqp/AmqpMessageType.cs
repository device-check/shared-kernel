using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared_kernel.Messaging.Amqp
{
    public enum AmqpMessageType
    {
        // Computer
        ComputerCreated,
        ComputerUpdated,
        ComputerDeleted,

        // DeviceHealth
        DeviceHealthKeyboardArrived,
        DeviceHealthKeyboardRemoved,
        DeviceHealthMouseArrived,
        DeviceHealthMouseRemoved,
        DeviceHealthDisplayArrivied,
        DeviceHealthDisplayRemoved
    }
}
