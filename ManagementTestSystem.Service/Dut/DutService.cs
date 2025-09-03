using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Entities.Default;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Service.Dut
{
    public class DutService : IDutService
    {
        private readonly IDutRepository _dutRepository;

        public DutService(IDutRepository dutRepository)
        {
            _dutRepository = dutRepository;
        }

        public bool CreateDefault()
        {
            var dutDefault = new DutDefault();

            var dutList = dutDefault.GetDefault();

            try
            {
                //Verify if DUT already exists and insert data
                foreach (var data in dutList)
                {
                    Insert(data);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<DutBase> GetAll()
        {
            return _dutRepository.GetAll();
        }

        public bool Insert(DutBase dutInput)
        {
            var dut = _dutRepository.GetbyIdentifier(dutInput.Identifier);
            if (dut != null) return false;

            var result = _dutRepository.Insert(dutInput);
            if (result == null) return false;

            return true;
        }
    }
}
