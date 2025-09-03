using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementTestSystem.Infra.Contexts
{
    public interface IMongoDbContext
    {
        IMongoDatabase GetDatabase();
    }
}
