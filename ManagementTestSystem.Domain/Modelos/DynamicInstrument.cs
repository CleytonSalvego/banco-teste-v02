using ManagementTestSystem.Domain.Interfaces;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManagementTestSystem.Domain.Modelos
{
    public class DynamicInstrument : Instrument, IGenericNodeList
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CustomName { get; set; }
        public string Description { get; set; }
        public string Identifier { get; set; }
        public string SerialNumber { get; set; }
        public string IpAdress { get; set; }
        public string DeviceName { get; set; }
        public int Protocol { get; set; }
        

        public List<DynamicCommand> Commands = new List<DynamicCommand>();

        public void AddCommands(List<DynamicCommand> commands)
        {
            Commands = commands;
        }

        public Guid AddCommand(string name, string command, int dlc= 11, int tipoComandoCAN = 0, string caracterFinal = "", int modoLeitura = 1, int posicaoLeitura = 0, string valor = "")
        {
            var input = new DynamicCommand()
            {
                Name = name,
                Command = command,
                DLC = dlc,
                TipoComandoCAN = tipoComandoCAN,
                CaracterFinal = caracterFinal,
                ModoLeitura = modoLeitura,
                PosicaoLeitura = posicaoLeitura,
                Valor = valor
            };

            Commands.Add(input);
            return input.Id;
        }

        public DynamicCommand GetCommand(string name)
        {
            //return Commands.TryGetValue(name, out var cmd) ? cmd : null;
            var command = Commands.Where(x => x.Name.Trim() == name.Trim()).FirstOrDefault();

            if (command is null)
                return null;

            return command;
        }

        public List<DynamicCommand> GetCommands()
        {
            return Commands;
        }

        public override void Open()
        {
            Log.Info("Instrumento conectado.");
        }

        public override void Close()
        {
            Log.Info("Instrumento desconectado.");
        }
    }

    public class DynamicCommand
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Command { get; set; }
        public int DLC { get; set; }
        public int TipoComandoCAN { get; set; }
        public string CaracterFinal { get; set; }
        public int ModoLeitura { get; set; }
        public int PosicaoLeitura { get; set; }
        public string Valor { get; set; }
    }
}
