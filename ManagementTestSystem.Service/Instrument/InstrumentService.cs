using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Entities.Default;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Service.PlanoTeste;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace ManagementTestSystem.Service.Instrument
{
    public class InstrumentService : IInstrumentService
    {
        private readonly IInstrumentRepository _repository;
        private readonly IInterfaceRepository _interfaceRepository;

        public InstrumentService(IInstrumentRepository repository, IInterfaceRepository interfaceRepository)
        {
            _repository = repository;
            _interfaceRepository = interfaceRepository;
        }

        public void CreateDefault()
        {
            //InstrumentDefault intrumentDefault = new InstrumentDefault();
            //var instrumentsList = intrumentDefault.GetInstrumentsDefault();
            //var instrumentCommandsList = intrumentDefault.GetInstrumentCommandsDefault();


            //foreach ( var instruments in instrumentsList )
            //{
            //    Insert(instruments);
            //}


            //foreach (var command in instrumentCommandsList)
            //{
            //    InterfaceBase interfaceBase = new InterfaceBase();
            //    var instrument = instrumentsList.Where(x => x.Id == command.IdInstrument).FirstOrDefault();

            //    if (instrument == null) continue;

            //    if (instrument.Identifier == "EC-01")
            //        interfaceBase = _interfaceRepository.GetByIdentifier("IT-10");

            //    if (instrument.Identifier == "Font-01")
            //        interfaceBase = _interfaceRepository.GetByIdentifier("IT-11");

            //    command.Interface = interfaceBase;

            //    InsertCommandDefault(command);
            //}
        }

        public List<DynamicInstrument> GetAll()
        {
            return _repository.GetAll();
        }

        public DynamicInstrument GetByName(string name)
        {
            return _repository.GetbyName(name);
        }

        public DynamicInstrument GetById(string id)
        {
            return _repository.GetById(id);
        }

        public Guid? Insert(DynamicInstrument input)
        {
            var data = _repository.GetbyName(input.Name);
            if (data != null) return null;

            var result = _repository.Insert(input);
            if (result == null) return null;

            return result.Id;
        }

        public Guid? Update(DynamicInstrument input)
        {
            var data = _repository.GetById(input.Id.ToString());
            if (data is null) return null;

            data.Name = input.Name;
            data.CustomName = input.CustomName;
            data.Description = input.Description;
            data.Identifier = input.Identifier;
            data.SerialNumber = input.SerialNumber;
            data.IpAdress = input.IpAdress;
            data.DeviceName = input.DeviceName;
            data.Protocol = input.Protocol;
            data.Commands = input.Commands;

            var result = _repository.Update(data);
            if (result == null) return null;

            return result.Id;
        }

        public List<InstrumentCommandBase> GetCommand(Guid IdInstrument)
        {
            return _repository.GetCommand(IdInstrument);
        }

        public List<InstrumentCommandGrid> GetCommandGrid(Guid IdInstrument)
        {
            var list = new List<InstrumentCommandGrid>();  
            var data = _repository.GetCommand(IdInstrument);

            if (data.Any())
            {
                foreach (var command in data)
                {
                    var commandGrid = new InstrumentCommandGrid
                    {
                        IdInstrument = command.IdInstrument,
                        Description = command.Description,
                        IdInterface = command.Interface.Id,
                        Interface = $"{command.Interface.Identifier} - {command.Interface.Code}",
                        Command = command.Command,
                    };

                    list.Add(commandGrid);
                }
            }

            return list;   
        }

        public bool InsertCommand(InstrumentCommandBase input)
        {
            var data = _repository.GetCommandById(input.Id);
            if (data != null) return false;

            var result = _repository.InsertCommand(input);
            if (result == null) return false;

            return true;
        }

        public bool InsertCommandDefault(InstrumentCommandBase input)
        {
            var data = _repository.GetCommandByDescription(input.Description);
            if (data != null) return false;

            var result = _repository.InsertCommand(input);
            if (result == null) return false;

            return true;
        }

        public void Delete(string id)
        {
            _repository.Delete(id);
        }
    }
}
