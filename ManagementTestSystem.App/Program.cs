using Autofac;
using ManagementTestSystem.App.Pages.Dut;
using ManagementTestSystem.App.Pages.Instrument;
using ManagementTestSystem.App.Pages.Interface;
using ManagementTestSystem.App.Pages.Telas;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Interfaces.Repositories;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Infra.Contexts;
using ManagementTestSystem.Infra.Repositories;
using ManagementTestSystem.NationalInstruments.Visa.Adapter;
using ManagementTestSystem.Service.Dut;
using ManagementTestSystem.Service.Instrument;
using ManagementTestSystem.Service.Interface;
using ManagementTestSystem.Service.PlanoTeste;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace ManagementTestSystem.App
{
    internal static class Program
    {
        public static IContainer Container;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            FinalizarProcessoExistente("ManagementTestSystem.App");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Container = ConfigureDependencyInjection();
            Application.Run(new frmMain(Container.Resolve<usrPlanoTeste>()));
        }

        static IContainer ConfigureDependencyInjection()
        {
            var builder = new ContainerBuilder();

            //Adapters

            builder.RegisterType<VisaManager>().As<IVisaManager>();

            builder.RegisterType<MongoDbContext>().As<IMongoDbContext>();
            builder.RegisterType<DutService>().As<IDutService>();
            builder.RegisterType<DutRepository>().As<IDutRepository>();
            builder.RegisterType<usrDutList>().UsingConstructor(typeof(IDutService)).SingleInstance();

            builder.RegisterType<InterfaceService>().As<IInterfaceService>();
            builder.RegisterType<InterfaceRepository>().As<IInterfaceRepository>();
            builder.RegisterType<usrInterfaceList>().UsingConstructor(typeof(IInterfaceService)).SingleInstance();

            builder.RegisterType<InstrumentService>().As<IInstrumentService>();
            builder.RegisterType<InstrumentRepository>().As<IInstrumentRepository>();
            builder.RegisterType<usrInstrumentList>().UsingConstructor(typeof(IInstrumentService), typeof(IInterfaceService)).SingleInstance();

            builder.RegisterType<usrPlanoTeste>().UsingConstructor(typeof(IInstrumentService), typeof(IVisaManager)).SingleInstance();
            //builder.RegisterType<usrTestPlan>().UsingConstructor(typeof(IDutService), typeof(IInstrumentService), typeof(IInterfaceService), typeof(IVisaManager)).SingleInstance();


            TestPlantExecutionService.InitTestPlantExecutionService();

            return builder.Build();
        }

        private static void FinalizarProcessoExistente(string nomeProcesso)
        {
            var processos = Process.GetProcessesByName(nomeProcesso).OrderByDescending(x => x.StartTime);
            var currentProcess = processos.FirstOrDefault();
            foreach (var processo in processos.Where(x => x.Id != currentProcess.Id))
            {
                try
                {
                    Console.WriteLine($"Finalizando o processo: {processo.ProcessName}");
                    processo.Kill();
                    processo.WaitForExit();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao finalizar processo: {ex.Message}");
                }
            }
        }


    }
}
