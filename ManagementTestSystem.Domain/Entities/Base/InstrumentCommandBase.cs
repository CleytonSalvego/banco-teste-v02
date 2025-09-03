using System;

namespace ManagementTestSystem.Domain.Entities.Base
{
    public class InstrumentCommandBase : Entity
    {
        public Guid? IdInstrument { get; set; }
        public string Description { get; set; }
        public InterfaceBase? Interface { get; set; }
        public string Command { get; set; }
    }

    public class InstrumentCommandGrid
    {
        public Guid? IdInstrument { get; set; }
        public string Description { get; set; }
        public Guid? IdInterface { get; set; }
        public string Interface { get; set; }
        public string Command { get; set; }
    }
}
