using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Service.MQTT;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Resources;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public class DynamicTestStep : TestStepCustom
    {
        private IResultListener _resultListener;
        private readonly IVisaManager _visaManager;
        public string StepName { get; set; }
        public DynamicInstrument Instrument { get; set; }
        public string CommandName { get; set; }

        public DynamicTestStep(IResultListener resultListener, 
                               IVisaManager visaManager)
        {
            _resultListener = resultListener;
            _visaManager = visaManager;
        }

        public override void Run()
        {
            var returnCommandSend = "";
            var comando = Instrument?.GetCommand(CommandName);
            var erro = "";
            var dados = new List<ResultColumn>();

            try
            {
                Verdict = Verdict.Pass;
                Resultado = returnCommandSend;

                //Usado para Teste
                Resultado = new Random().Next(0, 100).ToString();
                PublishLog("Resultado", returnCommandSend);

                //if (!string.IsNullOrEmpty(comando.Command))
                //{
                //    Log.Info($"Device Name: {Instrument.DeviceName}");
                //    Log.Info($"Comando Enviado: {comando.Command}");


                //    if(!_visaManager.IsOpenSession())
                //        _visaManager.OpenSession(Instrument.DeviceName);


                //    //returnCommandSend = _visaManager.QueryCommand(Instrument.DeviceName, comando.Command);
                //    //returnCommandSend = _visaManager.ObtemDados(Instrument.DeviceName, comando.Command);
                //    returnCommandSend = _visaManager.ObtemDados(comando.Command);

                //    Log.Info($"Resposta comando: {returnCommandSend}");
                //    PublishLog("Resposta", returnCommandSend);
                //    //_visaManager.Dispose();


                //    Verdict = Verdict.Pass;
                //    Resultado = returnCommandSend;
                //    PublishLog("Resultado", returnCommandSend);
                //}
                //else
                //{
                //    Verdict = Verdict.Fail;
                //    Resultado = "NOK";
                //    PublishLog("Erro", "Comando não encontrado");
                //}
            }
            catch (System.Exception ex)
            {
                Log.Info($"Erro ao enviar comando: {ex.Message}");
                Resultado = "Erro";
                PublishLog("Erro", ex.Message);
                //_visaManager.Dispose();
                Verdict = Verdict.Error;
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
