using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Modelos;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Services
{
    public interface IInstrumentService
    {
        void CreateDefault();
        void Delete(string id);

        List<DynamicInstrument> GetAll();

        DynamicInstrument GetByName(string name);

        DynamicInstrument GetById(string id);

        Guid? Insert(DynamicInstrument data);

        Guid? Update(DynamicInstrument data);

        bool InsertCommand(InstrumentCommandBase data);

        List<InstrumentCommandBase> GetCommand(Guid IdInstrument);

        List<InstrumentCommandGrid> GetCommandGrid(Guid IdInstrument);
    }
}
