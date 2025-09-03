using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Modelos;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Repositories
{
    public interface IInstrumentRepository
    {
        void Delete(string id);

        DynamicInstrument Insert(DynamicInstrument data);

        DynamicInstrument Update(DynamicInstrument data);

        InstrumentCommandBase InsertCommand(InstrumentCommandBase data);

        List<DynamicInstrument> GetAll();
        DynamicInstrument GetbyName(string name);

        DynamicInstrument GetById(string id);

        DynamicInstrument GetbyIdentifier(string identifier);

        InstrumentCommandBase GetCommandById(Guid id);

        InstrumentCommandBase GetCommandByDescription(string description);

        List<InstrumentCommandBase> GetCommand(Guid IdInstrument);
    }
}
