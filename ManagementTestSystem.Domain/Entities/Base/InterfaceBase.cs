using ManagementTestSystem.Domain.Enums;

namespace ManagementTestSystem.Domain.Entities.Base
{
    public class InterfaceBase : Entity
    {
        public string Code { get; set; }
        public string Identifier { get; set; }
        public InputOutputEnum? InputOutputType { get; set; }
        public ModuleEnum? Module { get; set; }
        public decimal? BaudRate { get; set; }
        public decimal? Power { get; set; }
        public decimal? Voltage { get; set; }
        public decimal? Current { get; set; }
    }
}
