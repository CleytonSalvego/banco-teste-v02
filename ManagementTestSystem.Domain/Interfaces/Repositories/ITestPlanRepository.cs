using ManagementTestSystem.Domain.Entities.Base;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Repositories
{
    public interface ITestPlanRepository
    {
        TestPlanBase Insert(TestPlanBase data);
        List<TestPlanBase> GetAll();
        TestPlanBase GetbyName(string name);

    }
}
