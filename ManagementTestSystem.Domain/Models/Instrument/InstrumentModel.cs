using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Models.Instrument
{
    public class InstrumentModel : IGenericInstrumentModelNodeList
    {
        public InstrumentBase Instrument { get; set; } = null;
        public List<InstrumentCommandBase> InstrumentCommands { get; set; } = null;
    }
}
