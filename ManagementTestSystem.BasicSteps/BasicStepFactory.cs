using OpenTap;
using System.Reflection;
using OpenTap.Plugins.BasicSteps;

namespace ManagementTestSystem.BasicSteps
{
    public static class BasicStepFactory
    {
        public static TestStep CreateStep(string stepType, Dictionary<string, object> parameters = null, List<TestStep> subSteps = null)
        {
            TestStep step = stepType switch
            {
                "DialogStep" => new DialogStep(),
                "DelayStep" => new DelayStep(),
                "IfStep" => new IfStep(),
                "RepeatStep" => new RepeatStep(),
                "ParallelStep" => new ParallelStep(),
                "SequenceStep" => new SequenceStep(),
                _ => throw new ArgumentException($"Tipo de etapa não suportado: {stepType}")
            };

            // Setar propriedades
            if (parameters != null)
            {
                foreach (var param in parameters)
                {
                    PropertyInfo prop = step.GetType().GetProperty(param.Key);
                    if (prop != null && prop.CanWrite)
                    {
                        try
                        {
                            object value = Convert.ChangeType(param.Value, prop.PropertyType);
                            prop.SetValue(step, value);
                        }
                        catch
                        {
                            prop.SetValue(step, param.Value);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Propriedade '{param.Key}' não encontrada em '{stepType}'. Ignorada.");
                    }
                }
            }

            // Adicionar substeps se aplicável
            if (subSteps != null && step is IStepContainer container)
            {
                foreach (var sub in subSteps)
                {
                    container.Steps.Add(sub);
                }
            }

            return step;
        }
    }
}
