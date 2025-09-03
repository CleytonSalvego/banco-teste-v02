using ManagementTestSystem.Domain.Modelos;
using System.Collections.Generic;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public static class InstrumentFactory
    {
        private static readonly List<DynamicInstrument> _instruments = new();

        public static List<DynamicInstrument> GetInstruments()
        {
            return _instruments;
        }
        
        public static DynamicInstrument CreateInstrument(string name, Dictionary<string, string> commands)
        {
            var inst = new DynamicInstrument
            {
                Name = name
            };

            foreach (var kvp in commands)
            {
                inst.AddCommand(kvp.Key, kvp.Value);
            }

            _instruments.Add(inst);
            return inst;
        }
        
    }
}
