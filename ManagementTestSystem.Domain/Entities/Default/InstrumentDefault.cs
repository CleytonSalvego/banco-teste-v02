using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementTestSystem.Domain.Entities.Default
{
    public class InstrumentDefault
    {
        List<InstrumentBase> InstrumentList = new List<InstrumentBase>();
        List<InstrumentCommandBase> IntrumentCommandList = new List<InstrumentCommandBase>();
        public InstrumentDefault() 
        {
            CreateInstrumentDeafult();
            CreateInstrumentCommandsDefault();
        }

        public List<InstrumentBase> GetInstrumentsDefault()
        {
            return InstrumentList;
        }

        private void CreateInstrumentDeafult()
        {
            InstrumentList.Add(CreateETSys());
            InstrumentList.Add(CreateEletronicLoad());
            InstrumentList.Add(CreateFont());
        }

        private InstrumentBase CreateETSys()
        {
            return new InstrumentBase
            {
                Name = "ETSys",
                Identifier = "ETSys-01",
                Description = "Módulo ETSys",
                //Protocol = ProtocolEnum.Private,
                Interface = InterfaceEnum.CANFD,
            };
        }

        private InstrumentBase CreateEletronicLoad()
        {
            return new InstrumentBase
            {
                Name = "Carga Eletrônica",
                Identifier = "EC-01",
                Description = "Carga Eletrônica DC Programável",
                //Protocol = ProtocolEnum.Private,
                Interface = InterfaceEnum.ETHERNET,
            };
        }

        private InstrumentBase CreateFont()
        {
            return new InstrumentBase
            {
                Name = "Fonte",
                Identifier = "Font-01",
                Description = "Fonte de Alimentação ",
                //Protocol = ProtocolEnum.Private,
                Interface = InterfaceEnum.ETHERNET,
            };
        }


        public List<InstrumentCommandBase> GetInstrumentCommandsDefault()
        {
            return IntrumentCommandList;
        }

        private void CreateInstrumentCommandsDefault()
        {
            IntrumentCommandList.Add(CreateCommandEletronicLoadSettings());
            IntrumentCommandList.Add(CreateCommandEletronicLoadEnable());
            IntrumentCommandList.Add(CreateCommandFontGetCurrentLoad());
            IntrumentCommandList.Add(CreateCommandFontSetVoltage28V());
            IntrumentCommandList.Add(CreateCommandFontCommandKeyComute());
            IntrumentCommandList.Add(CreateCommandFontDisable());
        }

        private InstrumentCommandBase CreateCommandEletronicLoadSettings()
        {
            var instrument = InstrumentList.Where(x => x.Identifier == "EC-01").FirstOrDefault();

            return new InstrumentCommandBase
            {
                IdInstrument = instrument.Id,
                Description = "Configurar Carga Eletrônica",
                Interface = null,
                Command = "",
            };
        }

        private InstrumentCommandBase CreateCommandEletronicLoadEnable()
        {
            var instrument = InstrumentList.Where(x => x.Identifier == "EC-01").FirstOrDefault();

            return new InstrumentCommandBase
            {
                IdInstrument = instrument.Id,
                Description = "Habilitar Carga Eletrônica ",
                Interface = null,
                Command = "",
            };
        }

        private InstrumentCommandBase CreateCommandFontGetCurrentLoad()
        {
            var instrument = InstrumentList.Where(x => x.Identifier == "Font-01").FirstOrDefault();

            return new InstrumentCommandBase
            {
                IdInstrument = instrument.Id,
                Description = "Medir Corrente de Carga",
                Interface = null,
                Command = "",
            };
        }

        private InstrumentCommandBase CreateCommandFontSetVoltage28V()
        {
            var instrument = InstrumentList.Where(x => x.Identifier == "Font-01").FirstOrDefault();

            return new InstrumentCommandBase
            {
                IdInstrument = instrument.Id,
                Description = "Configurar Fonte de Alimentação Externa",
                Interface = null,
                Command = "",
            };
        }

        private InstrumentCommandBase CreateCommandFontCommandKeyComute()
        {
            var instrument = InstrumentList.Where(x => x.Identifier == "Font-01").FirstOrDefault();

            return new InstrumentCommandBase
            {
                IdInstrument = instrument.Id,
                Description = "Comandar Chave de Comutação de Alimentação",
                Interface = null,
                Command = "",
            };
        }

        private InstrumentCommandBase CreateCommandFontDisable()
        {
            var instrument = InstrumentList.Where(x => x.Identifier == "Font-01").FirstOrDefault();

            return new InstrumentCommandBase
            {
                IdInstrument = instrument.Id,
                Description = "Desabilitar Fonte de Alimentação Externa",
                Interface = null,
                Command = "",
            };
        }

    }
}
