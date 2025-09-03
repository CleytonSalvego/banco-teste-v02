using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ConditionalTestPlanEnum
    {
        [Description("N/A")] NA = -1,
        [Description("IF")] IF = 1,
        [Description("Dialog")] Dialog = 2
    }
}
