using OpenTap;
using System.Collections.Generic;
using System.Reflection;
using System;
using OpenTap.Plugins.BasicSteps;
using System.Threading;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public static class BasicStepFactory
    {
        private static IResultListener _resultListener;
        private static string _stepType = "";

        public static OpenTap.TestStep CreateStep(IResultListener resultListener, string stepType, Dictionary<string, object> parameters = null)
        {
            _resultListener = resultListener;
            _stepType = stepType;

            // Criação do TestStep com base no tipo fornecido
            OpenTap.TestStep step = stepType switch
            {
                "DialogStep" => new DialogStep(),
                "DelayStep" => new DelayStep(),
                "IfStep" => new IfStep(),
                "RepeatStep" => new RepeatStep(),
                "ParallelStep" => new ParallelStep(),
                _ => throw new ArgumentException($"Tipo basico não suportado: {stepType}")
            };

            // Define propriedades básicas
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    var prop = step.GetType().GetProperty(param.Key, BindingFlags.Public | BindingFlags.Instance);
                    if (prop != null && prop.CanWrite)
                    {
                        try
                        {
                            var converted = Convert.ChangeType(param.Value, prop.PropertyType);
                            prop.SetValue(step, converted);
                        }
                        catch
                        {
                            prop.SetValue(step, param.Value);
                        }
                    }
                }
            }

            return step;
        }

    }
}
