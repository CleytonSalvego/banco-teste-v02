using ManagementTestSystem.Domain.Enums;
using System;

namespace ManagementTestSystem.Domain.Models.TestPlan
{
    public class TestPlanAddStepGridModel
    {
        public string Image { get; set; }
        public string Delete { get; set; }
        public Guid? IdInstrument { get; set; }
        public Guid? IdCommand { get; set; }
        public string Name { get; set; }
        public decimal Order { get; set; }
        public string StepName { get; set; }
        public string Type { get; set; }
        public string Duration { get; set; }
        public BasicFlowEnum? TypeStep { get; set; }
        public string Description { get; set; }
        public decimal Delay { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public string Variavel { get; set; }
        public decimal? OrderParent { get; set; }
        public bool IsUpdate { get; set; }
        public Guid? TestStepId { get; set; }
        public int? IdCondicional { get; set; }
        public decimal? IdEtapaComparador { get; set; }
        public string ResultadoEsperado { get; set; }
        public int? ComparacaoVerdadeira { get; set; }
        public int? ComparacaoFalsa { get; set; }
        public uint? Count { get; set; }
        public string LocalScript { get; set; }
        public string ArgumentosScript { get; set; }
        public string Executavel { get; set; }

    }
    
}
