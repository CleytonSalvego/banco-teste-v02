using MongoDB.Bson;
using MongoDB.Driver;
namespace ManagementTestSystem.Infra.Contexts
{
    public class MongoDbContext : IMongoDbContext
    {
        public IMongoDatabase GetDatabase()
        {
            //var databaseName = "etsysdb";
            //return new MongoClient("mongodb://localhost:27017").GetDatabase(databaseName);

            var client = new MongoClient("mongodb://localhost:27017");
            return client.GetDatabase("opentapdb");
        }
    }
}
