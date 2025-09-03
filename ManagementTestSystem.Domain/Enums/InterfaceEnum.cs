using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum InterfaceEnum
    {
        [Description("N/A")] NA = -1,
        CANFD = 0,
        ETHERNET = 1,
        RS232 = 2,
        USB = 3

    }
}
