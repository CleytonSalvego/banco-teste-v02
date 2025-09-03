using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Infra.Contexts;
using MongoDB.Driver;
using System.Collections.Generic;
using System;

namespace ManagementTestSystem.Infra.Repositories
{
    public class InterfaceRepository : IInterfaceRepository
    {
        private readonly IMongoDbContext _mongoDbContext;
        const string COLLECTION = "interfaces";

        public InterfaceRepository(IMongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext;
        }

        public List<InterfaceBase> GetAll()
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<InterfaceBase>(COLLECTION);
            var filter = Builders<InterfaceBase>.Filter.Empty;
            return collection.Find(filter).ToList();

        }

        public InterfaceBase GetById(Guid id)
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<InterfaceBase>(COLLECTION);
            return collection.Find(x => x.Id == id).FirstOrDefault();
        }

        public InterfaceBase Insert(InterfaceBase data)
        {
            try
            {
                var collection = _mongoDbContext.GetDatabase().GetCollection<InterfaceBase>(COLLECTION);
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

        public InterfaceBase GetByIdentifier(string indentifier)
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<InterfaceBase>(COLLECTION);
            return collection.Find(x => x.Identifier == indentifier).FirstOrDefault();
        }
    }
}
