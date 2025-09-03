using OpenTap;
using OpenTap.Plugins.BasicSteps;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ManagementTestSystem.Service.PlanoTeste
{
    [Display("Passo de Diálogo Personalizado", Group: "Exemplo", Description: "Este passo aguarda a interação do usuário.")]
    public class DialogStepCustom : DialogStep
    {
        private IResultListener _resultListener;

        // Adicionando uma propriedade para customizar o comportamento do passo
        [Display("Mensagem", "Digite a mensagem que será exibida no diálogo", "Configuração")]
        public string Mensagem { get; set; } = "Aperte OK para continuar";
        public decimal StepOrder { get; set; }
        public decimal? OrderParent { get; set; }
        public string StepName { get; set; }
        public string Resultado { get; private set; }

        public DialogStepCustom(IResultListener resultListener)
        {
            // Defina outras propriedades, como o título ou outras configurações do dialog, se necessário
            this.Title = "Passo de Teste Interativo";
            _resultListener = resultListener;
        }

        public override void Run()
        {
            // Exibindo a mensagem para o usuário no diálogo
            Log.Info($"Mensagem: {Mensagem}");

            //// Aqui você pode exibir o diálogo. O método `Display` pode ser usado para mostrar a interface de interação.
            ////Display($"Por favor, {Mensagem}.");

            //// Você pode realizar verificações ou aguardar interação do usuário. Exemplo:
            //if (UserConfirmed()) // Método fictício para verificar se o usuário clicou OK
            //{
            //    Log.Info("Usuário confirmou a ação, continuando o teste.");
            //}
            //else
            //{
            //    Log.Info("Usuário cancelou a ação, interrompendo o teste.");
            //    throw new TestStepFailedException("O teste foi interrompido pelo usuário.");
            //}

            // Criando as colunas com dados em arrays
            var resultado = new string[] { "OK" };

            // Criar lista de colunas de resultado
            var dados = new List<ResultColumn>();

            // Adicionar coluna
            dados.Add(new ResultColumn("Resultado", resultado));

            // Se precisar como array depois:
            ResultColumn[] colunasArray = dados.ToArray();

            // Cria uma ResultTable e adiciona ResultColumn
            var resultTable = new ResultTable("Resultado Dialog", colunasArray);

            // Publicar os resultados
            _resultListener.OnResultPublished(Id, resultTable);
        }

        // Método fictício para ilustrar o comportamento
        private bool UserConfirmed()
        {
            // Aqui você implementaria o mecanismo de verificar se o usuário clicou OK ou Cancelar no diálogo
            // Para fins de exemplo, vamos retornar verdadeiro como se o usuário sempre confirmar.
            return true;
        }
    }
}
