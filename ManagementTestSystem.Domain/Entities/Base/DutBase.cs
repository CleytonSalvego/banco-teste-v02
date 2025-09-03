using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces;

namespace ManagementTestSystem.Domain.Entities.Base
{
    public class DutBase : Entity, IGenericComboBox, IGenericNodeList
    {
        public string Identifier { get; set; }
        public string Name { get; set; }
        public ProtocolEnum Protocol { get; set; }
        public string Interface { get; set; }
        public string Address { get; set; }
        public decimal IOTimeout { get; set; }
        public decimal LockHoldOff { get; set; }
        public decimal Retries {  get; set; }
        public bool LockQueries { get; set; }
        public bool LockInstrument { get; set; }
    }
}
