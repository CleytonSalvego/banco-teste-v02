using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Service.MQTT;
using OpenTap;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public class TestStepIFCustom : IFStepCustom
    {
        private IResultListener _resultListener;

        public TestStepIFCustom(IResultListener resultListener)
        {
            _resultListener = resultListener;
        }

        public override void Run()
        {
            try
            {
                if (EtapaComparada == null || string.IsNullOrWhiteSpace(EtapaComparada.Resultado))
                {
                    Log.Warning("Etapa comparada inválida ou sem resultado.");
                    return;
                }

                var resultado = EtapaComparada.Resultado.Trim().Replace(".",",");
                var esperado = ValorEsperado.Trim();
                var result = false;

                Log.Info($"Valores para comparação: Esperado {esperado}, Resultado {resultado}, Operação {Operacao.ToString()}.");

                try
                {
                    // Tenta converter os valores em double para comparação numérica
                    if (decimal.TryParse(resultado, out decimal valorResultado) && decimal.TryParse(esperado, out decimal valorEsperado))
                    {
                        Log.Info($"Valores convertidos para decimal.");
                        Log.Info($"Resultado {valorResultado}.");
                        Log.Info($"Esperado {valorEsperado}.");
                        Log.Info($"Comparativo {valorResultado < valorEsperado}.");


                        result = Operacao switch
                        {
                            OperacaoCondicional.Igual => valorResultado == valorEsperado,
                            OperacaoCondicional.Diferente => valorResultado != valorEsperado,
                            OperacaoCondicional.Maior => valorResultado > valorEsperado,
                            OperacaoCondicional.Menor => valorResultado < valorEsperado,
                            OperacaoCondicional.MaiorOuIgual => valorResultado >= valorEsperado,
                            OperacaoCondicional.MenorOuIgual => valorResultado <= valorEsperado,
                            _ => false
                        };

                        Log.Info($"Retorno Comparação {result}.");
                    }
                    else
                    {
                        Log.Info($"Valores considerados texto.");
                        // Comparação de string caso não seja numérico
                        result = Operacao switch
                        {
                            OperacaoCondicional.Igual => resultado == esperado,
                            OperacaoCondicional.Diferente => resultado != esperado,
                            _ => false
                        };
                    }

                }
                catch (System.Exception ex)
                {

                    Log.Info($"Erro comparação {ex.Message}.");
                }

                
                Verdict = result == true ? Verdict.Pass : Verdict.Fail;
                Resultado = result == true ? "passou" : "falhou";

                PublishLog("Valor Comparado", $"{(resultado)}");
                PublishLog("Valor Esperado", $"{(esperado)}");
                PublishLog("Comparação", $"{(Operacao.ToString())}");
                PublishLog("Resultado", $"{(result == true ? "Verdadeiro" : "Falso")}");
                Log.Info($"Resultado Comparação {(result == true ? "Verdadeiro" : "Falso")}.");
            }
            catch (System.Exception ex)
            {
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
                };

                TestPlantExecutionService.Insert(input);

                MQTTService.PublishMessageAsync(input);
                OpenTap.TapThread.Sleep(250);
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
