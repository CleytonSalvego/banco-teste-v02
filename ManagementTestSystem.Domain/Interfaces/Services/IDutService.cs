using ManagementTestSystem.Domain.Entities.Base;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Services
{
    public interface IDutService
    {
        bool CreateDefault();

        List<DutBase> GetAll();

        bool Insert(DutBase dutBase);
    }
}
