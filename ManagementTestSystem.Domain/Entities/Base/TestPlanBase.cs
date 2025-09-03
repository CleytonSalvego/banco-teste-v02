using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Entities.Base
{
    public class TestPlanBase : Entity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<DutBase>? Duts { get; set; }
        public List<InstrumentModel>? Instruments { get; set; }
        public List<TestPlanAddStepModel>? TestPlanSteps { get; set; }
    }
}
