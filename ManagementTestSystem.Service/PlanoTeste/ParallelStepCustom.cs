using OpenTap.Plugins.BasicSteps;
using System.Collections.Generic;
using System.Linq;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public class ParallelStepCustom : ParallelStep
    {
        public string PlanTestName { get; set; }
        public string Resultado { get; set; }

        public decimal StepOrder { get; set; }

        public decimal? OrderParent { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public string Variavel { get; set; }
        public string StepName { get; set; }

        public void AdicionarChildSteps(List<OpenTap.TestStep> stepsFilhos)
        {

            if (stepsFilhos != null && stepsFilhos.Any())
            {
                foreach (var step in stepsFilhos)
                    ChildTestSteps.Add(step);
            }
        }
    }
}
