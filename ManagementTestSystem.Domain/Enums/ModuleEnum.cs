using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ModuleEnum
    {
        [Description("N/A")] 
        NA = -1,
        [Description("Power")]
        Power = 1,
        [Description("Voltage")]
        Voltage = 2,
        [Description("Analog Current")]
        AnalogCurrent = 3,
        [Description("Digital Industrial")]
        DigitalIndustrial = 4,
        [Description("Eletronic Load")]
        EletronicLoad = 5,
        [Description("Analog Power")]
        AnalogPower = 6,

    }
}
