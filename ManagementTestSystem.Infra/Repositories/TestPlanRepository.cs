using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Infra.Contexts;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManagementTestSystem.Infra.Repositories
{
    public class TestPlanRepository : ITestPlanRepository
    {
        private readonly IMongoDbContext _mongoDbContext;
        const string COLLECTION = "testplan";


        public TestPlanRepository(IMongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext;
        }

        public List<TestPlanBase> GetAll()
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanBase>(COLLECTION);
            var filter = Builders<TestPlanBase>.Filter.Empty;
            return collection.Find(filter).ToList();

        }

        public TestPlanBase GetbyName(string name)
        {
            if (!VerifyCollectionExists()) return null;

            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanBase>(COLLECTION);
            return collection.Find(x => x.Name == name).FirstOrDefault();

        }

        public TestPlanBase Insert(TestPlanBase data)
        {
            try
            {
                var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanBase>(COLLECTION);
                collection.InsertOne(data);
                return data;
            }
            catch (Exception)
            {
                return null;
            }

        }

        private bool VerifyCollectionExists()
        {
            return _mongoDbContext.GetDatabase().ListCollectionNames().ToList().Contains(COLLECTION);

        }
    }
}
