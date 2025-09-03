using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Entities.Default
{
    public class InterfacesDefault
    {
        public List<InterfaceBase> InterfacesList = new List<InterfaceBase>();


        public InterfacesDefault()
        {
            CreateDefault();
        }

        public List<InterfaceBase> GetInterfacesDefault()
        {
            return InterfacesList;
        }

        private void CreateDefault()
        {
            InterfacesList.Add(InterfaceMTAC());
            InterfacesList.Add(InterfaceMTII());
            InterfacesList.Add(InterfaceMTAT());
            InterfacesList.Add(InterfaceMTOS());
            InterfacesList.Add(InterfaceEletronicLoad());
            InterfacesList.Add(InterfaceFont());
        }

        private InterfaceBase InterfaceMTAC()
        {
            return new InterfaceBase
            {
                Code = "MTA-C",
                Identifier = "IT-5",
                InputOutputType = InputOutputEnum.Input,
                Module = ModuleEnum.AnalogCurrent,
                BaudRate = 100,
                Power = null,
                Voltage = null,
                Current = null
            };
        }

        private InterfaceBase InterfaceMTII()
        {
            return new InterfaceBase
            {
                Code = "MTI-I",
                Identifier = "IT-6",
                InputOutputType = InputOutputEnum.Input,
                Module = ModuleEnum.DigitalIndustrial,
                BaudRate = null,
                Power = null,
                Voltage = null,
                Current = null
            };
        }

        private InterfaceBase InterfaceMTAT()
        {
            return new InterfaceBase
            {
                Code = "MTA-T",
                Identifier = "IT-7",
                InputOutputType = InputOutputEnum.Input,
                Module = ModuleEnum.AnalogPower,
                BaudRate = 100,
                Power = null,
                Voltage = null,
                Current = null
            };
        }

        private InterfaceBase InterfaceMTOS()
        {
            return new InterfaceBase
            {
                Code = "MTO-S",
                Identifier = "IT-9",
                InputOutputType = InputOutputEnum.Output,
                Module = ModuleEnum.DigitalIndustrial,
                BaudRate = null,
                Power = null,
                Voltage = 28,
                Current = null
            };
        }

        private InterfaceBase InterfaceEletronicLoad()
        {
            return new InterfaceBase
            {
                Code = "Carga Eletrônica",
                Identifier = "IT-10",
                InputOutputType = InputOutputEnum.Output,
                Module = ModuleEnum.EletronicLoad,
                BaudRate = null,
                Power = null,
                Voltage = null,
                Current = 2
            };
        }

        private InterfaceBase InterfaceFont()
        {
            return new InterfaceBase
            {
                Code = "Fonte de Alimentação",
                Identifier = "IT-11",
                InputOutputType = InputOutputEnum.Output,
                Module = ModuleEnum.Power,
                BaudRate = null,
                Power = null,
                Voltage = null,
                Current = 2
            };
        }

    }
}
