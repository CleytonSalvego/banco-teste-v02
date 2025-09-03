using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces;

namespace ManagementTestSystem.Domain.Entities.Base
{
    public class InstrumentBase : Entity, IGenericComboBox, IGenericNodeList
    {
        public string Name { get; set; }
        public string Identifier { get; set; }
        public string Description { get; set; }
        public InterfaceEnum? Interface { get; set; }
        public ProtocolEnum? Protocol { get; set; }
        public string Address { get; set; }
        public decimal IOTimeout { get; set; }
        public decimal LockHoldOff { get; set; }
        public decimal Retries { get; set; }
        public bool LockQueries { get; set; }
        public bool LockInstrument { get; set; }
        public string DeviceConnected { get; set; }

    }
}
