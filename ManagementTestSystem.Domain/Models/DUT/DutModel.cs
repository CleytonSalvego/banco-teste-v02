using ManagementTestSystem.Domain.Enums;


namespace ManagementTestSystem.Domain.Models.DUT
{
    public class DutModel
    {
        public string Identifier { get; set; }
        public string Name { get; set; }
        public ProtocolEnum Protocol { get; set; }
        public string Interface { get; set; }
    }
}
