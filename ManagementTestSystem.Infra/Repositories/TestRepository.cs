using ManagementTestSystem.Domain.Models.DUT;
using ManagementTestSystem.Infra.Contexts;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementTestSystem.Infra.Repositories
{
    public class TestRepository : ITestRepository
    {
        private readonly IMongoDbContext _mongoDbContext;

        public TestRepository(IMongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext;
        }

        public void Teste()
        {
            //var client = new MongoClient("mongodb://localhost:27017");
            //var collection = client.GetDatabase("etsysdb").GetCollection<BsonDocument>("duts");

            var collection = _mongoDbContext.GetDatabase().GetCollection<BsonDocument>("duts");

            var item = new DutModel { Name = "Teste2" };
            var data = BsonSerializer.Deserialize<BsonDocument>(item.ToJson());
            collection.InsertOne(data);


            

            var filter = Builders<BsonDocument>.Filter.Eq("Name", "Teste2");
            var document = collection.Find(filter).First();
            Console.WriteLine(document);



            //var collection = _database.GetCollection<BsonDocument>("duts");
            //var filter = Builders<BsonDocument>.Filter.Eq("name", "Teste");
            //var document = collection.Find(filter).First();
            //Console.WriteLine(document);
        }
    }
}
