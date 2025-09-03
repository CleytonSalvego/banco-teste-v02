using ManagementTestSystem.Domain.Entities.Base;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Repositories
{
    public interface IInterfaceRepository
    {
        InterfaceBase Insert(InterfaceBase data);

        List<InterfaceBase> GetAll();
        InterfaceBase GetById(Guid id);

        InterfaceBase GetByIdentifier(string indentifier);
    }
}
