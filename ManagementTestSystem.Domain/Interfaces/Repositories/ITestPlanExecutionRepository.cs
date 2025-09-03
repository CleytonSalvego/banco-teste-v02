using ManagementTestSystem.Domain.Modelos;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Repositories
{
    public interface ITestPlanExecutionRepository
    {
        TestPlanDTO Insert(TestPlanDTO data);
        List<TestPlanDTO> GetAll();
        List<TestPlanDTO> GetAllByName(string name);
        List<TestPlanDTO> GetHistoric(string name);
        TestPlanDTO GetbyName(string name);
        TestPlanDTO GetbyVariavel(string name);
    }
}
