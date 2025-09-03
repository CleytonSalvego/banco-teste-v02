using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Entities.Default;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Service.Interface
{
    public class InterfaceService : IInterfaceService
    {
        private readonly IInterfaceRepository _repository;

        public InterfaceService(IInterfaceRepository repository)
        {
            _repository = repository;
        }

        public void CreateInterfacesDefault()
        {
            InterfacesDefault interfaceDefault = new InterfacesDefault();
            var interfacesList = interfaceDefault.GetInterfacesDefault();

            foreach (var item in interfacesList)
            {
                var interfaceExists = _repository.GetByIdentifier(item.Identifier);
                if (interfaceExists == null)
                    Insert(item);
            }
        }

        public List<InterfaceBase> GetAll()
        {
            return _repository.GetAll();
        }

        public bool Insert(InterfaceBase input)
        {
            var dut = _repository.GetById(input.Id);
            if (dut != null) return false;

            var result = _repository.Insert(input);
            if (result == null) return false;

            return true;
        }

        public InterfaceBase GetById(Guid Id)
        {
            return _repository.GetById(Id);
        }

        public InterfaceBase GetByIdentifier(string identifier)
        {
            return _repository.GetByIdentifier(identifier);
        }
    }
}
