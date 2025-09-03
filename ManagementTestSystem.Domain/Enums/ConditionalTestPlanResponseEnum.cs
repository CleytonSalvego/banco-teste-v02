using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ConditionalTestPlanResponseEnum
    {
        //[Description("N/A")] NA = -1,
        [Description("YES/NO")] YESNO = 1,
        [Description("OK/CANCEL")] OKCANCEL = 2,
    }
}
