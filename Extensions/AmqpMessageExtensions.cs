using shared_kernel.Messaging.Amqp;

namespace shared_kernel.Extensions
{
    public static class AmqpMessageExtensions
    {
        public static string ToRoutingKey(this AmqpMessageSource source)
        {
            return source switch
            {
                AmqpMessageSource.device_check_computer_management => "device-check.computer-management",
                AmqpMessageSource.device_check_os_agent => "device-check.os-agent",

                _ => ""
            };
        }

        public static string ToRoutingKey(this AmqpMessageType source)
        {
            return source switch
            {
                AmqpMessageType.ComputerCreated => "computer.created",
                AmqpMessageType.ComputerUpdated => "computer.updated",
                AmqpMessageType.ComputerDeleted => "computer.deleted",

                AmqpMessageType.DeviceHealthKeyboardArrived => "devicehealth.keyboardarrived",
                AmqpMessageType.DeviceHealthKeyboardRemoved => "devicehealth.keyboardremoved",
                AmqpMessageType.DeviceHealthMouseArrived => "devicehealth.mousearrived",
                AmqpMessageType.DeviceHealthMouseRemoved => "devicehealth.mouseremoved",
                AmqpMessageType.DeviceHealthDisplayArrivied => "devicehealth.displayarrived",
                AmqpMessageType.DeviceHealthDisplayRemoved => "devicehealth.displayremoved"                
            };
        }

        public static AmqpMessageType ToAmqpMessageType(this string amqpMessageType)
        {
            return amqpMessageType switch
            {
                "computer.created" => AmqpMessageType.ComputerCreated,
                "computer.updated" => AmqpMessageType.ComputerUpdated,
                "computer.deleted" => AmqpMessageType.ComputerDeleted,

                "devicehealth.keyboardarrived" => AmqpMessageType.DeviceHealthKeyboardArrived,
                "devicehealth.keyboardremoved" => AmqpMessageType.DeviceHealthKeyboardRemoved,
                "devicehealth.mousearrived" => AmqpMessageType.DeviceHealthMouseArrived,
                "devicehealth.mouseremoved" => AmqpMessageType.DeviceHealthMouseRemoved,
                "devicehealth.displayarrived" => AmqpMessageType.DeviceHealthDisplayArrivied,
                "devicehealth.displayremoved" => AmqpMessageType.DeviceHealthDisplayRemoved               
            };
        }

        public static AmqpMessageSource ToAmqpMessageSource(this string routingKey)
        {
            return routingKey switch
            {
                "device-check.computer-management" => AmqpMessageSource.device_check_computer_management,
                "device-check.os-agent" => AmqpMessageSource.device_check_os_agent                
            };
        }

        public static string ToIdentifier(this AmqpSpecVersion version)
        {
            return version switch 
            { 
                AmqpSpecVersion.V1_0_0 => "1.0.0" 
            };
        }

        public static AmqpSpecVersion ToAmqpSpecVersion(this string version)
        {
            return version switch
            {
                "1.0.0" => AmqpSpecVersion.V1_0_0                
            };
        }
    }
}
