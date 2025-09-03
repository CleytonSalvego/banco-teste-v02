using ManagementTestSystem.Domain.Entities.Base;

namespace ManagementTestSystem.Domain.Models.TestPlan
{
    public class TestPlanAddStepConditionalBase
    {
        public string Message { get; set; }
        public bool Abort { get; set; }
        public decimal Delay { get; set; }
        public InstrumentCommandBase Command { get; set; } = null;
    }
}
