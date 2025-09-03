using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Infra.Contexts;
using MongoDB.Driver;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace ManagementTestSystem.Infra.Repositories
{
    public class InstrumentRepository : IInstrumentRepository
    {
        private readonly IMongoDbContext _mongoDbContext;
        const string COLLECTIONInstruments = "instrumentos";
        //const string COLLECTIONInstrumentsCommands = "instrumentscommand";

        public InstrumentRepository(IMongoDbContext mongoDbContext)
        {
            _mongoDbContext = mongoDbContext;
        }

        public List<DynamicInstrument> GetAll()
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
            var filter = Builders<DynamicInstrument>.Filter.Empty;
            
            return collection.Find(filter).SortBy(p => p.Name).ToList();

        }

        public DynamicInstrument GetbyIdentifier(string identifier)
        {
            var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
            return collection.Find(x => x.Identifier == identifier).FirstOrDefault();
        }

        public DynamicInstrument GetbyName(string name)
        {
            if (!VerifyCollectionExists()) return null;

            var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
            return collection.Find(x => x.Name == name).FirstOrDefault();

        }

        public DynamicInstrument GetById(string id)
        {
            if (!VerifyCollectionExists()) return null;

            var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
            return collection.Find(x => x.Id == new Guid(id)).FirstOrDefault();

        }

        public void Delete(string id)
        {
            if (!VerifyCollectionExists()) return;

            var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
            var filter = Builders<DynamicInstrument>.Filter.Eq("Id", new Guid(id));
            collection.DeleteOne(filter);

        }

        public DynamicInstrument Insert(DynamicInstrument data)
        {
            try
            {
                var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
                collection.InsertOne(data);
                return data;
            }
            catch (Exception)
            {
                return null;
            }

        }

        public DynamicInstrument Update(DynamicInstrument data)
        {
            try
            {
                var collection = _mongoDbContext.GetDatabase().GetCollection<DynamicInstrument>(COLLECTIONInstruments);
                var filter = Builders<DynamicInstrument>.Filter.Eq("Id", data.Id);
                var update = Builders<DynamicInstrument>.Update.Set(x => x.Name, data.Name)
                                                               .Set(x => x.CustomName, data.CustomName)
                                                               .Set(x => x.Description, data.Description)
                                                               .Set(x => x.Identifier, data.Identifier)
                                                               .Set(x => x.SerialNumber, data.SerialNumber)
                                                               .Set(x => x.IpAdress, data.IpAdress)
                                                               .Set(x => x.Commands, data.Commands)
                                                               .Set(x => x.DeviceName, data.DeviceName)
                                                               .Set(x => x.Commands, data.Commands);


                collection.UpdateOneAsync(filter, update);
                return data;
            }
            catch (Exception)
            {
                return null;
            }

        }

        public InstrumentCommandBase InsertCommand(InstrumentCommandBase data)
        {
            //try
            //{
            //    var collection = _mongoDbContext.GetDatabase().GetCollection<InstrumentCommandBase>(COLLECTIONInstrumentsCommands);
            //    collection.InsertOne(data);
            //    return data;
            //}
            //catch (Exception)
            //{
            //    return null;
            //}

            return new InstrumentCommandBase();
        }

        public InstrumentCommandBase GetCommandById(Guid id)
        {
            //if (!VerifyCollectionExists()) return null;

            //var collection = _mongoDbContext.GetDatabase().GetCollection<InstrumentCommandBase>(COLLECTIONInstrumentsCommands);
            //return collection.Find(x => x.Id == id).FirstOrDefault();

            return new InstrumentCommandBase();

        }

        public InstrumentCommandBase GetCommandByDescription(string description)
        {
            //if (!VerifyCollectionExists()) return null;

            //var collection = _mongoDbContext.GetDatabase().GetCollection<InstrumentCommandBase>(COLLECTIONInstrumentsCommands);
            //return collection.Find(x => x.Description == description).FirstOrDefault();

            return new InstrumentCommandBase();
        }

        public List<InstrumentCommandBase> GetCommand(Guid IdInstrument)
        {
            //if (!VerifyCollectionExists()) return null;

            //var collection = _mongoDbContext.GetDatabase().GetCollection<InstrumentCommandBase>(COLLECTIONInstrumentsCommands);
            //return collection.Find(x => x.IdInstrument == IdInstrument).ToList();

            return new List<InstrumentCommandBase>();
        }

        private bool VerifyCollectionExists()
        {
            return _mongoDbContext.GetDatabase().ListCollectionNames().ToList().Contains(COLLECTIONInstruments);

        }
    }
}
