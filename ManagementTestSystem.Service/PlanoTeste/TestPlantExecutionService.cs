using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Infra.Contexts;
using ManagementTestSystem.Infra.Repositories;
using System.Collections.Generic;
using System.Xml.Linq;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public static class TestPlantExecutionService
    {
        private static ITestPlanExecutionRepository _repository;

        public static void InitTestPlantExecutionService()
        {
            _repository = new TestPlanExecutionRepository(new MongoDbContext());
        }

        public static List<TestPlanDTO> GetAll()
        {
            return _repository.GetAll();
        }

        public static List<TestPlanDTO> GetAllByName(string name)
        {
            return _repository.GetAllByName(name);
        }

        public static List<TestPlanDTO> GetHistoric(string name)
        {
            return _repository.GetHistoric(name);
        }

        public static TestPlanDTO GetByName(string name)
        {
            return _repository.GetbyName(name);
        }

        public static bool Insert(TestPlanDTO input)
        {
            var result = _repository.Insert(input);
            if (result == null) return false;

            return true;
        }

        public static TestPlanDTO ObterUltimoRegistro(string variavel)
        {
            return _repository.GetbyVariavel(variavel);
        }
    }
}
