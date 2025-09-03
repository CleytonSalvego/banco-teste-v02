using System;

namespace ManagementTestSystem.Domain.Modelos
{
    public class TestPlanDTO
    {
        public Guid? Id { get; set; } = Guid.NewGuid();
        public string PlanTestName { get; set; }
        public string StepName { get; set; }
        public string Name { get; set; }
        public decimal Order { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public string Variavel { get; set; }
        public DateTime ExecutionDate { get; set; }
    }

    public class TestPlanGraficoDTO
    {
        public string Description { get; set; }
        public DateTime ExecutionDate { get; set; }
    }
}
