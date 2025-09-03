using ManagementTestSystem.Domain.Enums;
using OpenTap;
using OpenTap.Plugins.BasicSteps;

namespace ManagementTestSystem.Service.PlanoTeste
{
    [Display("IFStepCustom", Group: "Custom Steps", Description: "Etapa de IF customizada.")]
    public class IFStepCustom : IfStep
    {
        public string PlanTestName { get; set; }
        public string Type { get; set; }

        public string Description { get; set; }
        public string StepName { get; set; }

        public decimal StepOrder { get; set; }

        public decimal? OrderParent { get; set; }

        public TestStepCustom? EtapaComparada { get; set; }

        public int? OrdemEtapaComparada { get; set; }

        public string ValorEsperado { get; set; }

        public OperacaoCondicional? Operacao { get; set; }

        public int? ComparacaoVerdadeira { get; set; }

        public int? ComparacaoFalsa { get; set; }
        
        public string Resultado { get; set; }


        public override void Run()
        {

        }
    }
}
