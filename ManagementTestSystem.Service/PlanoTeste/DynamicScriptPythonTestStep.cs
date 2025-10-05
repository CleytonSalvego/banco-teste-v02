using ManagementTestSystem.Domain.Modelos;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace ManagementTestSystem.Service.PlanoTeste
{
    [Display("Python Script Step", "Executa um script Python durante o plano de teste", "Custom Steps")]
    public class DynamicScriptPythonTestStep : TestStepCustom
    {
        private IResultListener _resultListener;

        public string StepName { get; set; } = "Python Step";

        [FilePath]
        public string LocalScript { get; set; } = @"";

        public string ArgumentosScript { get; set; } = "";

        public string Executavel { get; set; } = @"";

        public DynamicScriptPythonTestStep(IResultListener resultListener)
        {
            _resultListener = resultListener;
        }

        public override void Run()
        {
            //Verdict = Verdict.Pass;
            //PublishLog("Resultado", "Script Executado");

            if (string.IsNullOrWhiteSpace(LocalScript) || !File.Exists(LocalScript))
            {
                var erro = $"Script python não encontrado: {LocalScript}";
                Log.Error(erro);
                Verdict = Verdict.Fail;
                Resultado = erro;
                PublishLog("Erro", erro);
                return;
            }

            try
            {
                if (DelaySecs > 0.0)
                    TapThread.Sleep(Convert.ToInt32(DelaySecs * 1000));

                var psi = new ProcessStartInfo
                {
                    FileName = Executavel,
                    Arguments = $"\"{LocalScript}\" {ArgumentosScript}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = new Process { StartInfo = psi })
                {
                    process.Start();

                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if ((!string.IsNullOrEmpty(error)) || (process.ExitCode != 0))
                    {
                        Verdict = Verdict.Fail;
                        Resultado = output;
                        PublishLog("Erro", output);
                        Log.Error("Erro ao executar script Python: " + output);
                    }
                    else
                    {
                        Verdict = Verdict.Pass;
                        Resultado = output;
                        PublishLog("Resultado", output);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("Erro ao executar script Python: " + ex.Message);
                Verdict = Verdict.Error;
                PublishLog("Erro", ex.Message);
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
                    Variavel = Variavel
                };
                OpenTap.TapThread.Sleep(250);

                TestPlantExecutionService.Insert(input);

                //MQTTService.PublishMessageAsync(input);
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
