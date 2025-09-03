using ManagementTestSystem.Domain.Enums;
using System;

namespace ManagementTestSystem.Domain.Models.TestPlan
{
    public class TestPlanAddStepSettingsConditionalIFModel
    {

        public TestPlanAddStepSettingsConditionalIFModel()
        {
            Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public decimal ConditionalIF {  get; set; }
        public ConditionalEqualsEnum? Equals { get; set; }
        public ConditionalThenEnum? Then { get; set; }
        public string Description { get; set; }

    }
}
