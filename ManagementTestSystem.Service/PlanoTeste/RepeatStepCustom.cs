using OpenTap;
using OpenTap.Plugins.BasicSteps;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManagementTestSystem.Service.PlanoTeste
{

    [Display("Repeat Step Custom", Description: "Step de repetição customizado", Group: "Custom Steps")]
    public class RepeatStepCustom : TestStepCustom
    {
        public string StepName { get; set; }

        public uint Count { get; set; } = 1;

        public bool PermitirCancelar { get; set; } = false;

        public List<OpenTap.TestStep> StepsParaExecutar { get; set; } = new List<OpenTap.TestStep>();

        //public override void Run()
        //{
        //    if (Count <= 0)
        //    {
        //        Log.Warning("Nenhuma repetição será executada porque Count <= 0.");
        //        return;
        //    }

        //    for (int i = 0; i < Count; i++)
        //    {
        //        Log.Info($"Iniciando repetição {i + 1} de {Count}...");

        //        if (PermitirCancelar)
        //        {
        //            Log.Warning("Execução cancelada pelo usuário.");
        //            break;
        //        }

        //        //RunChildSteps((IEnumerable<ResultParameter>)StepsParaExecutar);

        //        foreach (var step in StepsParaExecutar)
        //        {
        //            if (step == null) continue;

        //            // Executa cada step no contexto atual
        //            RunChildStep(step);
                    
        //        }
        //    }
        //}

        public RepeatStep CriarDinamicamente(string nome, uint count, List<OpenTap.TestStep> stepsFilhos)
        {
            var repeat = new RepeatStep
            {
                Name = string.IsNullOrWhiteSpace(nome) ? "Repeat Step" : nome,
                Count = count == 0 ? 4294967295 : count,
            };

            if (stepsFilhos != null && stepsFilhos.Any())
            {
                foreach (var step in stepsFilhos)
                    repeat.ChildTestSteps.Add(step);
            }

            return repeat;
        }
    }

    //public class RepeatStepCustom : RepeatStep
    //{
    //    public string PlanTestName { get; set; }
    //    public string Type { get; set; }

    //    public string Description { get; set; }
    //    public string StepName { get; set; }

    //    public decimal StepOrder { get; set; }

    //    public string Resultado { get; set; }

    //    public RepeatStep Create(string name, int count, bool permitirCancelar, List<OpenTap.TestStep> stepList)
    //    {
    //        if (count < 0)
    //            throw new ArgumentException("O número de repetições não pode ser negativo.", nameof(count));

    //        var repeatStep = new RepeatStep
    //        {
    //            Name = string.IsNullOrWhiteSpace(name) ? "Repeat Step" : name,
    //            Count = (uint)count
    //        };

    //        //if (permitirCancelar)
    //        //{
    //        //    // adiciona a verificação de cancelamento como primeiro child
    //        //    repeatStep.ChildTestSteps.Add(new CancelCheckStep());
    //        //}

    //        if (stepList != null && stepList.Any())
    //        {
    //            foreach (var step in stepList)
    //                if (step != null)
    //                    repeatStep.ChildTestSteps.Add((ITestStep)step);
    //        }

    //        return repeatStep;
    //    }
    //}
}
