using ManagementTestSystem.Domain.Entities.Base;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Services
{
    public interface ITestPlanService
    {
        List<TestPlanBase> GetAll();

        bool Insert(TestPlanBase dutBase);
    }
}
