using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Modelos;
using OpenTap;
using System.Collections.Generic;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public static class StepFactory
    {
        private static readonly List<DynamicTestStep> _steps = new();

        public static DynamicTestStep CreateStep(string name, 
                                                 DynamicInstrument instrument, 
                                                 string commandName,
                                                 IResultListener resultListener,
                                                 IVisaManager _visaManager)
        {
            var step = new DynamicTestStep(resultListener, _visaManager)
            {
                StepName = name,
                Instrument = instrument,
                CommandName = commandName
            };

            _steps.Add(step);
            return step;
        }

        public static List<DynamicTestStep> GetSteps()
        {
            return _steps;
        }
    }
}
