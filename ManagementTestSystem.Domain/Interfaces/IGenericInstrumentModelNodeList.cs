using ManagementTestSystem.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementTestSystem.Domain.Interfaces
{
    public interface IGenericInstrumentModelNodeList
    {
        public InstrumentBase Instrument { get; set; }
        public List<InstrumentCommandBase> InstrumentCommands { get; set; }
    }
}
