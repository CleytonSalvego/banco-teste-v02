using ManagementTestSystem.Domain.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace ManagementTestSystem.Service.PlanoTeste
{
    //[XmlRoot("TestPlan")]
    //public class TestPlan
    //{
    //    [XmlAttribute("type")]
    //    public string Type { get; set; }

    //    [XmlArray("Steps")]
    //    [XmlArrayItem("TestStep")]
    //    public List<TestStep>? Steps { get; set; }

    //    // Mapeia <Package.Dependencies>
    //    [XmlArray("Package.Dependencies")]
    //    [XmlArrayItem("Package")]
    //    public List<PackageDependency> PackageDependencies { get; set; }
    //}

    //public class TestStep
    //{
    //    [XmlAttribute("type")]
    //    public string Type { get; set; }

    //    [XmlAttribute("Id")]
    //    public Guid Id { get; set; }

    //    public string StepName { get; set; }

    //    public string Variavel { get; set; }

    //    // Só existe em DelayStepCustom
    //    public decimal? StepOrder { get; set; }
    //    public int? DelaySecs { get; set; }

    //    // Só existe em TestSteps dinâmicos
    //    public Instrument? Instrument { get; set; }
    //    public string CommandName { get; set; }

    //    // O <Name> aparece em todo TestStep
    //    [XmlElement("Name")]
    //    public NamedElement? Name { get; set; }

    //    public Guid? EtapaComparada { get; set; }
    //    public int? OrdemEtapaComparada { get; set; }
    //    public string ValorEsperado { get; set; }
    //    public OperacaoCondicional? Operacao { get; set; }
    //    public int? ComparacaoVerdadeira { get; set; }
    //    public int? ComparacaoFalsa { get; set; }

    //    // Para possíveis sub-passos (aqui vazio no seu XML)
    //    [XmlArray("ChildTestSteps")]
    //    [XmlArrayItem("TestStep")]
    //    public List<TestStep>? ChildTestSteps { get; set; }
    //}

    //public class NamedElement
    //{
    //    [XmlAttribute("Metadata")]
    //    public string Metadata { get; set; }

    //    [XmlText]
    //    public string Value { get; set; }
    //}

    //public class Instrument
    //{
    //    public Guid Id { get; set; }
    //    public string CustomName { get; set; }
    //    public string Description { get; set; }
    //    public string Identifier { get; set; }
    //    public string SerialNumber { get; set; }
    //    public string IpAdress { get; set; }
    //    public string DeviceName { get; set; }
    //    public int Protocol { get; set; }
    //    public string CaracterFinal { get; set; }
    //    public string Name { get; set; }
    //}

    //public class PackageDependency
    //{
    //    [XmlAttribute("Name")]
    //    public string Name { get; set; }

    //    [XmlAttribute("Version")]
    //    public string Version { get; set; }
    //}






    [XmlRoot("TestPlan")]
    public class TestPlan
    {
        [XmlAttribute("type")]
        public string Type { get; set; }

        [XmlArray("Steps")]
        [XmlArrayItem("TestStep")]
        public List<TestStep> Steps { get; set; }

        [XmlArray("Package.Dependencies")]
        [XmlArrayItem("Package")]
        public List<Package> PackageDependencies { get; set; }
    }

    public class TestStep
    {
        [XmlAttribute("type")]
        public string Type { get; set; }

        [XmlAttribute("Id")]
        public Guid Id { get; set; }

        public string PlanTestName { get; set; }
        public string Resultado { get; set; }
        // Só existe em DelayStepCustom
        public decimal? StepOrder { get; set; }
        public int? DelaySecs { get; set; }
        public string TypeStep { get; set; } // cuidado: "Type" já é usado como atributo
        public string Description { get; set; }
        public string Variavel { get; set; }
        public string StepName { get; set; }
        public string Action { get; set; }
        public string TargetStep { get; set; }
        public string TargetVerdict { get; set; }
        public uint? Count { get; set; }
        public bool? Retry { get; set; }
        public bool? ClearVerdict { get; set; }
        public MaxCount MaxCount { get; set; }
        public StepName Name { get; set; }

        public Guid? EtapaComparada { get; set; }
        public int? OrdemEtapaComparada { get; set; }
        public string ValorEsperado { get; set; }
        public OperacaoCondicional? Operacao { get; set; }
        public int? ComparacaoVerdadeira { get; set; }
        public int? ComparacaoFalsa { get; set; }

        [XmlArray("ChildTestSteps")]
        [XmlArrayItem("TestStep")]
        public List<TestStep> ChildTestSteps { get; set; }

        public Instrument? Instrument { get; set; }
        public string CommandName { get; set; }
        public OrderParent OrderParent { get; set; }
        public string LocalScript { get; set; }
        public string ArgumentosScript { get; set; }
        public string Executavel { get; set; }

    }

    public class MaxCount
    {
        public int Value { get; set; }
        public bool IsEnabled { get; set; }
    }

    public class StepName
    {
        [XmlAttribute("Metadata")]
        public string Metadata { get; set; }

        [XmlText]
        public string Value { get; set; }
    }

    public class Instrument
    {
        public Guid Id { get; set; }
        public string CustomName { get; set; }
        public string Description { get; set; }
        public string Identifier { get; set; }
        public string SerialNumber { get; set; }
        public string IpAdress { get; set; }
        public string DeviceName { get; set; }
        public int Protocol { get; set; }
        public string Name { get; set; }
    }

    public class OrderParent
    {
        [XmlAttribute("type")]
        public string Type { get; set; }

        [XmlText]
        public string Value { get; set; }
    }

    public class Package
    {
        [XmlAttribute("Name")]
        public string Name { get; set; }

        [XmlAttribute("Version")]
        public string Version { get; set; }
    }



    public static class TapPlanLoader
    {
        public static TestPlan Load(string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(TestPlan));
                using (var fs = new FileStream(filePath, FileMode.Open))
                {
                    var result = (TestPlan)serializer.Deserialize(fs);
                    return result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new TestPlan();
            }

            
        }
    }
}
