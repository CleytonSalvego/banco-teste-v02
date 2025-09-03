using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ConditionalTypeResponseEnum
    {
        [Description("Text")]
        Text = 1,
        [Description("Value")]
        Value = 2,
        [Description("Hexadecimal")]
        Hexadecimal = 3,
        [Description("Boolean")]
        Boolean = 4,
    }
}
