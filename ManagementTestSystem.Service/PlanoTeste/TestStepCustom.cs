namespace ManagementTestSystem.Service.PlanoTeste
{
    public class TestStepCustom : OpenTap.TestStep
    {
        public string PlanTestName {get; set;}
        public string Resultado { get; set; }

        public decimal StepOrder { get; set; }
        public decimal? OrderParent { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public string Variavel { get; set; }

        public int? DelaySecs { get; set; }

        public override void Run()
        {
            
        }
    }
}
