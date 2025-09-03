using ManagementTestSystem.Domain.Entities.Base;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Services
{
    public interface IInterfaceService
    {
        List<InterfaceBase> GetAll();

        InterfaceBase GetById(Guid Id);

        InterfaceBase GetByIdentifier(string identifier);

        bool Insert(InterfaceBase input);

        void CreateInterfacesDefault();
    }
}
