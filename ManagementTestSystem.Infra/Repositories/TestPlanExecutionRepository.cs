using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Infra.Contexts;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManagementTestSystem.Infra.Repositories
{
    public class TestPlanExecutionRepository : ITestPlanExecutionRepository
    {
        private readonly IMongoDbContext _mongoDbContext;
        const string COLLECTION = "testplanexecution";


        public TestPlanExecutionRepository(IMongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext;
        }

        public List<TestPlanDTO> GetAll()
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanDTO>(COLLECTION);
            var filter = Builders<TestPlanDTO>.Filter.Empty;
            return collection.Find(filter).ToList();

        }

        public List<TestPlanDTO> GetAllByName(string name)
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanDTO>(COLLECTION);
            return collection.Find(x => x.PlanTestName == name).ToList();

        }

        public List<TestPlanDTO> GetHistoric(string name)
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanDTO>(COLLECTION);
            return collection.Find(x => x.PlanTestName == name).SortByDescending(x => x.ExecutionDate).Limit(100).ToList();

        }

        public TestPlanDTO GetbyName(string name)
        {
            if (!VerifyCollectionExists()) return null;

            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanDTO>(COLLECTION);
            return collection.Find(x => x.PlanTestName == name).FirstOrDefault();

        }

        public TestPlanDTO Insert(TestPlanDTO data)
        {
            try
            {
                var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanDTO>(COLLECTION);
                collection.InsertOne(data);
                return data;
            }
            catch (Exception)
            {
                return null;
            }

        }

        public TestPlanDTO GetbyVariavel(string name)
        {
            if (!VerifyCollectionExists()) return null;

            var collection = _mongoDbContext.GetDatabase().GetCollection<TestPlanDTO>(COLLECTION);

            return collection.Find(r => r.Variavel == name)
                             .SortByDescending(r => r.ExecutionDate)
                             .Limit(1)
                             .FirstOrDefault();
        }

        private bool VerifyCollectionExists()
        {
            return _mongoDbContext.GetDatabase().ListCollectionNames().ToList().Contains(COLLECTION);

        }
    }
}
