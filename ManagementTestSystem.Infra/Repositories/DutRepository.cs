using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Infra.Contexts;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManagementTestSystem.Infra.Repositories
{
    public class DutRepository : IDutRepository
    {
        private readonly IMongoDbContext _mongoDbContext;
        const string COLLECTIONInstruments = "duts";

        public DutRepository(IMongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext;
        }

        public List<DutBase> GetAll()
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<DutBase>(COLLECTIONInstruments);
            var filter = Builders<DutBase>.Filter.Empty;
            return collection.Find(filter).ToList();

        }

        public DutBase GetbyIdentifier(string identifier)
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<DutBase>(COLLECTIONInstruments);
            return collection.Find(x => x.Identifier == identifier).FirstOrDefault();
        }

        public DutBase GetbyName(string name)
        {
            if (!VerifyCollectionExists()) return null;

            var collection = _mongoDbContext.GetDatabase().GetCollection<DutBase>(COLLECTIONInstruments);
            return collection.Find(x => x.Name == name).FirstOrDefault();

        }

        public DutBase Insert(DutBase data)
        {
            try
            {
                var collection = _mongoDbContext.GetDatabase().GetCollection<DutBase>(COLLECTIONInstruments);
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
            return _mongoDbContext.GetDatabase().ListCollectionNames().ToList().Contains(COLLECTIONInstruments);

        }
    }
}
