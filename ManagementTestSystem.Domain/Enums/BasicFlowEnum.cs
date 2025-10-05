using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum BasicFlowEnum
    {
        [Description("Delay")]
        Delay = 1,
        [Description("IF")]
        IF = 2,
        [Description("Loop")]
        Loop = 3,
        [Description("Paralelo")]
        Paralelo = 4,
        [Description("Python")]
        Python = 5,


        //[Description("Dialog")]
        //Dialog = 2,


        //[Description("Message")]
        //Message = 4,
        //[Description("Command")]
        //Command = 5,
        //[Description("N/A")]
        //NA = 6


    }
}
