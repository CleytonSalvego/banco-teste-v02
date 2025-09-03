using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Service.MQTT;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManagementTestSystem.Service.PlanoTeste
{
    [Display("DelayStepCustom", Group: "Custom Steps", Description: "Etapa de Delay customizada.")]
    public class DelayStepCustom : TestStepCustom
    {
        private IResultListener _resultListener;
        public string StepName { get; set; }

        public double DelaySecs { get; set; } = 0.1;

        public DelayStepCustom(IResultListener resultListener)
        {
            _resultListener = resultListener;
        }

        public override async void Run()
        {
            try
            {
                if (DelaySecs < 0)
                {
                    PublishLog("Erro", "Delay menor que zero");
                    Verdict = Verdict.Fail;
                    Resultado = "erro";
                    return;
                }

                TapThread.Sleep(Convert.ToInt32(DelaySecs * 1000));
                Verdict = Verdict.Pass;
                Resultado = "";
                
            }
            catch (Exception ex)
            {
                PublishLog("Erro", ex.Message);
                Verdict = Verdict.Fail;
                Resultado = "erro";
            }
            finally
            {
                var input = new TestPlanDTO()
                {
                    PlanTestName = PlanTestName,
                    StepName = StepName,
                    Name = Name,
                    Order = StepOrder,
                    Type = Type,
                    Description = Description,
                    Status = Verdict.ToString(),
                    Result = Resultado,
                    ExecutionDate = DateTime.Now,
                };

                TestPlantExecutionService.Insert(input);

                //await MQTTService.PublishMessageAsync(input);
                //OpenTap.TapThread.Sleep(250);
            }

        }

        private void PublishLog(string Title, string message)
        {
            var dados = new List<ResultColumn>();
            string[] resultado = new string[] { message };
            dados = new List<ResultColumn>();
            dados.Add(new ResultColumn($"{StepName}", resultado));
            ResultColumn[] colunasArray = dados.ToArray();
            var resultTable = new ResultTable(Title, colunasArray);
            _resultListener.OnResultPublished(Id, resultTable);
        }
    }
}
