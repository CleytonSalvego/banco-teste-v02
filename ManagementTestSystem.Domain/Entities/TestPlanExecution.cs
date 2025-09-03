using ManagementTestSystem.Domain.Enums;
using System;

namespace ManagementTestSystem.Domain.Entities
{
    public class TestPlanExecution : Entity
    {
        public Guid IdTestPlan {  get; set; }
        public Guid IdInstrument { get; set; }
        public Guid IdInstrumentCommand { get; set; }
        public Guid IdTestPlanExecutionParent { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ConditionalTestPlanEnum Conditional {  get; set; }
        public float Duration { get; set; }
        public int Order { get; set; }
        public string Command { get; set; }
    }
}
