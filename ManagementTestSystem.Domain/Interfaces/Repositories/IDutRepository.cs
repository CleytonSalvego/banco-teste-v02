using ManagementTestSystem.Domain.Entities.Base;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Repositories
{
    public interface IDutRepository
    {
        DutBase Insert(DutBase data);

        List<DutBase> GetAll();
        DutBase GetbyName(string name);

        DutBase GetbyIdentifier(string identifier);
    }
}
