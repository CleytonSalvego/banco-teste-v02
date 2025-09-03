using OpenTap;
using OpenTap.Plugins.BasicSteps;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public class TestPlanBuilder
    {

        private string directory = $"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Files\\PlanosTeste";

        private CancellationTokenSource _cancellationToken;

        private readonly OpenTap.TestPlan _plan;
        public string CustomName { get; set; }
        public bool IsRunning { get; set; } = false;

        public TestPlanBuilder()
        {
            _plan = new OpenTap.TestPlan();
            _cancellationToken = new CancellationTokenSource();
        }

        public TestPlanBuilder(string customName)
        {
            _plan = new OpenTap.TestPlan();
            _cancellationToken = new CancellationTokenSource();
            CustomName = customName;
        }

        public void AddStep(ITestStep step)
        {
            _plan.ChildTestSteps.Add(step);
            //_plan.ChildTestSteps.Add(new DelayStep { DelaySecs = 25, Name = "Delay1" });
        }

        public ITestStep GetStepByName(string nameStep)
        {
            var step = _plan.ChildTestSteps.Where(x => x.Name == nameStep).FirstOrDefault();
            return step;
        }

        public async Task Execute(IResultListener listener)
        {
            var resultListeners = new List<IResultListener>();
            resultListeners.Add(listener);
            IsRunning = true;           
            // Execute the TestPlan. This is the equivalent of the Run button in the TAP GUI.
            //_plan.Execute(resultListeners);

            _cancellationToken.Token.Register(() =>
            {
                Console.WriteLine("Cancelamento solicitado, abortando a thread...");
                TapThread.Current?.Abort();
            });

            try
            {
                await _plan.ExecuteAsync(resultListeners, null, null, _cancellationToken.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Execução cancelada pelo usuário.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro inesperado: " + ex.Message);
            }
            finally
            {
                _cancellationToken.Dispose();
            }

           
        }

        //public OpenTap.TestPlan Execute()
        //{
        //    var resultListeners = new List<FileResultListener>();
        //    resultListeners.Add(new FileResultListener());

        //    // Execute the TestPlan. This is the equivalent of the Run button in the TAP GUI.
        //    _plan.Execute(resultListeners);
        //    return _plan;
        //}

        public void Save()
        {
            VerificarArquivoExiste(CustomName);
            string myFilePath = Path.Combine(directory, CustomName + ".TapPlan");
            _plan.Save(myFilePath);
        }

        public void Stop()
        {
            try
            {
                if (_cancellationToken != null && !_cancellationToken.IsCancellationRequested)
                {
                    // isso dispara o callback que chama TapThread.Current.Abort()
                    _cancellationToken.Cancel();
                    IsRunning = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro inesperado: " + ex.Message);
            }
           
        }

        private void VerificarArquivoExiste(string nome)
        {
            // Garante que o diretório existe
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var fileName = $"{nome}.TapPlan";

            if (File.Exists($"{directory}\\{fileName}"))
                File.Delete($"{directory}\\{fileName}");


            //// Lista todos os nomes de arquivos no diretório (sem o caminho completo)
            //var nomesArquivos = Directory.GetFiles(directory).Select(Path.GetFileName).ToList();

            //for (int i = 0; i < nomesArquivos.Count; i++)
            //{
            //    nomesArquivos[i] = Path.GetFileNameWithoutExtension(nomesArquivos[i]);
            //}

            //// Verifica se o nome já existe
            //if (nomesArquivos.Contains(nome))
            //{

            //    if (File.Exists(nome))
            //        File.Delete(nome);

            //    //// Remove extensão se houver
            //    //string nomeSemExtensao = Path.GetFileNameWithoutExtension(nome);
            //    //string extensao = Path.GetExtension(nome);

            //    //// Gera um nome único com GUID
            //    //string novoNome = $"{nomeSemExtensao}_{Guid.NewGuid()}{extensao}";
            //    //return novoNome;
            //}

            //// Se não existe, retorna o nome original
            //return nome;
        }

    }
}
