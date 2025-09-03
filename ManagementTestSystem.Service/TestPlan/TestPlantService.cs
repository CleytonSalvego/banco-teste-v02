using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Interfaces.Services;
using System.Collections.Generic;

namespace ManagementTestSystem.Service.TestPlan
{
    public class TestPlantService : ITestPlanService
    {
        private readonly ITestPlanRepository _repository;

        public TestPlantService(ITestPlanRepository repository)
        {
            _repository = repository;
        }

        public List<TestPlanBase> GetAll()
        {
            return _repository.GetAll();
        }

        public bool Insert(TestPlanBase input)
        {
            var dut = _repository.GetbyName(input.Name);
            if (dut != null) return false;

            var result = _repository.Insert(input);
            if (result == null) return false;

            return true;
        }
    }
}
