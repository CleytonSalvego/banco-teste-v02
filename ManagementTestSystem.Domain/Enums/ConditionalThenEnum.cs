using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ConditionalThenEnum
    {
        [Description("Run Children")]
        RunChildren = 1,
        
        [Description("Passed")]
        Passed = 2,
        
        [Description("Failed")]
        Failed = 3

    }
}
