using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ConditionalComparator
    {
        [Description("Equal")]
        Equal = 1,
        [Description("Contains")]
        Contains = 2,
        [Description("Different")]
        Different = 3,
        [Description(">")]
        BiggerThan = 4,
        [Description("<")]
        LeesThan = 5,
        [Description(">=")]
        BiggerOrEqualThan = 6,
        [Description("<=")]
        LessOrEqualThan = 7
        
    }
}
