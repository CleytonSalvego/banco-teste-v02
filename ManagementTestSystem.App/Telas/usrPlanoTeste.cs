using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using ManagementTestSystem.App.Pages.TestPlan.Settings;
using ManagementTestSystem.App.Shared;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Domain.Models.TestPlan;
using ManagementTestSystem.Service.PlanoTeste;
using OpenTap;
using ScottPlot.Palettes;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using vxlapi_NET;
using ScrollBars = Janus.Windows.GridEX.ScrollBars;

namespace ManagementTestSystem.App.Pages.Telas
{

    public partial class usrPlanoTeste : UserControl
    {
        private Guid delayGuid = new Guid("d0036f7b-6c91-4e76-81da-3417cb62a888");
        private Guid dialogGuid = new Guid("51289404-181c-473a-821c-00fc5e3e3d32");
        private Guid ifGuid = new Guid("f7f2ddc6-72fe-40a1-9395-904c93e3363e");

        TestPlanBuilder planoTesteBuilder = new TestPlanBuilder();

        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        Stopwatch stopwatchTotal = new Stopwatch();
        TimeSpan timeSpanTotal = new TimeSpan();
        int progressValueIncrement = 0;
        bool stopExecution = true;

        private readonly IInstrumentService _instrumentService;
        private readonly IVisaManager _visaManager;

        List<DynamicInstrument> instrumentos = new List<DynamicInstrument>();
        List<DynamicTestStep> etapas = new List<DynamicTestStep>();

        public ImageList imageList = new ImageList();
        List<TestPlanAddStepGridModel> dataGrid = new List<TestPlanAddStepGridModel>();

        private List<TestPlanAddStepGridModel> gridPlanoTeste = new List<TestPlanAddStepGridModel>();
        private List<DynamicTestStep> etapasPlanoTeste = new List<DynamicTestStep>();

        private string _logFilePath;
        private string _filePath;
        private readonly SynchronizationContext _syncContext;
        private StreamWriter _writer;
        private bool chartIsOpen = false;
        private bool visualizacaoIsOpen = false;

        public usrPlanoTeste(IInstrumentService instrumentService, 
                             IVisaManager visaManager)
        {
            InitializeComponent();
            _instrumentService = instrumentService;
            _logFilePath = _logFilePath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "");
            _syncContext = SynchronizationContext.Current;

            // Define o caminho padrão
            string folder = Path.Combine($"{_logFilePath}\\Files", "Logs");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, $"TestPlan_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            _visaManager = visaManager;
        }

        private void usrPlanoTeste_Load(object sender, EventArgs e)
        {
            ConfigureUserControl();

            progressBarDuration.BackgroundFormatStyle.BackColor = Color.WhiteSmoke;
            progressBarDuration.ProgressFormatStyle.BackColor = Color.DarkGreen;
            LoadTreeViewMainBlank();
            hidePanelSettingsStep();
            grdList.FormattingRow += Grid_FormattingRow;

            timer.Tick += new EventHandler(timer_tick);
            timer.Interval = 100; //100 ms = 10 seconds
            timer.Enabled = true;
            btnHistorico.Visible = false;
            btnVisualizar.Visible = false;
            chartIsOpen = false;
            visualizacaoIsOpen = false;
        }

        private void ConfigureUserControl()
        {
            progressBarDuration.Minimum = 0;
            progressBarDuration.Maximum = 0;
            progressBarDuration.ResetText();
            lblDurationTotal.Text = "00:00:00";

            txtNome.Text = "";
            txtNome.Visible = false;
            lblNome.Text = "Nome";
            lblNome.Visible = true;

            txtTestPlanDescription.Text = "";
            txtTestPlanName.Text = "";
            txtTestPlanDescription.Visible = false;
            txtTestPlanName.Visible = false;

            lblTestPlanName.Text = "";
            lblTestPlanName.Visible = false;
            lblTestPlanDescription.Text = "";
            lblTestPlanDescription.Visible = false;

            trvMain.Nodes.Clear();
            grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;

        }

        private void timer_tick(object source, EventArgs e)
        {
            if (!stopwatchTotal.IsRunning) return;
            if (stopExecution == true) return;

            var time = stopwatchTotal.Elapsed;
            lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);

            if (progressBarDuration.Value >= progressBarDuration.Maximum)
                progressBarDuration.Value = 0;

            progressBarDuration.Value += 5;

        }

        private void LoadTreeViewMainBlank()
        {
            LoadImagesTreeView();

            trvMain.Nodes.Clear();
            trvMain.ImageList = imageList;
            trvMain.CheckBoxes = false;
            trvMain.Enabled = true;

            TreeNode rootBasicFlow = trvMain.Nodes.Add("Básicos  ");
            ColorNode(rootBasicFlow, Color.DimGray, Color.DimGray, false, true);
            rootBasicFlow.ImageIndex = 0;
            rootBasicFlow.SelectedImageIndex = 0;

            var enumValues = Enum.GetValues(typeof(BasicFlowEnum)).Cast<BasicFlowEnum>().Select(x => new { Value = (int)x, Name = x.ToString() });

            foreach (var item in enumValues)
            {
                rootBasicFlow.Nodes.Add(GetGuidBasicStep(item.Name), item.Name);
            }

            rootBasicFlow.ExpandAll();

            TreeNode rootInstrument = trvMain.Nodes.Add("Instrumentos  ");
            ColorNode(rootInstrument, Color.DimGray, Color.DimGray, false, true);
            rootInstrument.ImageIndex = 1;
            rootInstrument.SelectedImageIndex = 1;

            instrumentos = _instrumentService.GetAll();
            foreach (var item in instrumentos)
            {
                TreeNode rootInstrumentCommand = rootInstrument.Nodes.Add(item.Id.ToString(), $"{item.Name}");

                if (!item.Commands.Any())
                    continue;

                var listaComandos = item.Commands.OrderBy(x => x.Name);

                foreach (var comando in listaComandos)
                {

                    if (comando.Name is null || comando.Command is null)
                        continue;

                    rootInstrumentCommand.Nodes.Add(item.Id.ToString(), $"{comando.Name}");
                }

            }

            rootInstrument.Expand();


            //trvMain.ExpandAll();
            //strvMain.CollapseAll();

        }

        private string GetGuidBasicStep(string basicDescriotion)
        {
            switch (basicDescriotion)
            {
                case "Delay": return delayGuid.ToString();
                case "Dialog": return delayGuid.ToString();
                case "IF": return delayGuid.ToString();
                default: return Guid.Empty.ToString();
            }
        }

        private void ColorNode(TreeNode node, Color color, Color backColor, bool setBackColor = false, bool setBoldParent = false)
        {
            if (setBackColor)
            {
                node.ForeColor = Color.White;
                node.BackColor = backColor;
            }


            if (setBoldParent)
            {
                node.ForeColor = setBackColor == true ? Color.White : Color.Black;
                node.NodeFont = new Font(Font, FontStyle.Bold);
            }


            foreach (TreeNode child in node.Nodes)
            {
                child.ForeColor = color;
                child.NodeFont = new Font(Font, FontStyle.Bold);
                if (child.Nodes != null && child.Nodes.Count > 0)
                    ColorNode(child, color, color, false);
            }
        }

        private void LoadImagesTreeView()
        {
            var directory = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            directory = directory.Replace("\\bin\\Debug", "");
            imageList.Images.Clear();
            imageList.Images.Add(new Bitmap($@"{directory}\\Resources\\background_blank.png"));
            imageList.Images.Add(new Bitmap($@"{directory}\\Resources\\add3.png"));
            imageList.Images.Add(new Bitmap($@"{directory}\\Resources\\final.png"));
            imageList.Images.Add(new Bitmap($@"{directory}\\Resources\\inactive_circle.png"));
            imageList.Images.Add(new Bitmap($@"{directory}\\Resources\\check.png"));
            
        }

        private void trvMain_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //Cria instrumento
            if (e.Node.Parent == null && e.Node.Text.TrimEnd() == "Instrumentos")
            {
                var form = new frmCadastroInstrumento(_instrumentService, _visaManager);
                form.ShowDialog();
                instrumentos = _instrumentService.GetAll();
                var nodeInstrument = modFunction.GetNodeByText(trvMain.Nodes, "Instrumentos");

                Console.WriteLine(instrumentos);

                foreach (var item in instrumentos)
                {
                    var node = modFunction.GetNodeByText(nodeInstrument.Nodes, $"{item.Name}");
                    if (nodeInstrument.Nodes.Contains(node))
                        nodeInstrument.Nodes.Remove(node);

                    TreeNode rootInstrumentCommand = nodeInstrument.Nodes.Add(item.Id.ToString(), $"{item.Name}");
                    
                    if (!item.Commands.Any())
                        continue;

                    foreach (var comando in item.Commands)
                    {

                        if (comando.Name is null || comando.Command is null)
                            continue;

                        rootInstrumentCommand.Nodes.Add(item.Id.ToString(), $"{comando.Name}");
                    }

                }
                //trvMain.ExpandAll();
                //trvMain.CollapseAll();

                return;
            }

            if (e.Node.Parent != null && e.Node.Parent.Parent != null && e.Node.Parent.Parent.Text.TrimEnd() == "Instrumentos")
            {

                //AddCoStep(e.Node);
                AddSimpleStep(e.Node, "Instrumento");
                //trvMain.ExpandAll();
                //trvMain.CollapseAll();
                return;
            }

            //if (e.Node.Parent != null && e.Node.Text == "Instrumentos")
            //{
            //    AddCommandStep(e.Node);
            //    trvMain.ExpandAll();
            //    return;
            //}


            if (e.Node.Parent != null && e.Node.Parent.Text.TrimEnd() == "Básicos")
            {

                AddSimpleStep(e.Node, e.Node.Text.TrimEnd());
                //trvMain.ExpandAll();
                //trvMain.CollapseAll();

                //switch (e.Node.Text)
                //{
                //    case "Delay":
                //        //ShowDelayAddStep(e);
                //        AddBasicStep(e.Node, e.Node.Text);
                //        trvMain.ExpandAll();
                //        break;

                //    //case "Dialog":
                //    //    // ShowDialogAddStep(e);
                //    //    DialogAddStep(e);
                //    //    trvMain.ExpandAll();
                //    //    break;

                //    //case "IF":
                //    //    //ShowIFAddStep(e);
                //    //    IFAddStep(e);
                //    //    trvMain.ExpandAll();
                //    //    break;



                //    //case "Command":
                //    //    //ShowDelayAddStep(e);
                //    //    CommandAddStep(e);
                //    //    trvMain.ExpandAll();
                //    //    break;


                //    default:
                //        Console.WriteLine("Nothing");
                //        trvMain.ExpandAll();
                //        break;
                //}
            }


            //trvMain.Refresh();  
            //trvMain.ExpandAll();
            //trvMain.CollapseAll();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var parent = this.ParentForm;
            if (parent == null || parent.GetType() != typeof(frmMain))
                return;

            parent.Close();

            //Panel panelContainer = (parent as frmMain).Controls["panelContainer"] as Panel;

            //modFunction.RemoveControl(panelContainer, this);
        }

        private void Grid_FormattingRow(object sender, RowLoadEventArgs e)
        {
            if (e.Row.RowType != RowType.Record)
                return;

            var resultValue = e.Row.Cells["Result"].Value?.ToString();

            if (resultValue == "executando")
            {
                e.Row.Cells["Result"].FormatStyle = new GridEXFormatStyle() { FontBold = TriState.True, ForeColor = Color.SteelBlue };
            }
            else if (resultValue == "finalizado")
            {
                e.Row.Cells["Result"].FormatStyle = new GridEXFormatStyle() { FontBold = TriState.True, ForeColor = Color.DarkGreen };
            }
            else
            {
                e.Row.Cells["Result"].FormatStyle = new GridEXFormatStyle() { FontBold = TriState.True, ForeColor = Color.DimGray };
            }
        }

        private void Log(string message)
        {
            var fullMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";

            if (message == "\\n")
            {
                _writer.WriteLine();
            }
            else
            {
                _writer.WriteLine(fullMessage);
            }
               
            _writer.Flush();

            if (txtLogs != null && !txtLogs.IsDisposed)
            {
                var newLine = message == "\\n" ? Environment.NewLine : fullMessage + Environment.NewLine;
                _syncContext.Post(_ => txtLogs.AppendText(newLine), null);
            }
        }

        private void Executor_PlanoIniciado(object sender, TestPlanRunStartedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                Log($"Início plano de teste {e.TestPlanRun.TestPlanName}.");
                Log($"\\n");
            });
        }

        private void Executor_PlanoFinalizado(object sender, TestPlanRunCompletedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                Log($"Término plano de teste {e.TestPlanRun.TestPlanName}.");
                //Thread.Sleep(500);
                _writer.Flush();
                _writer.Close();

                stopExecution = true;
                stopwatchTotal.Stop();

                var time = stopwatchTotal.Elapsed;
                lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);
                progressBarDuration.Value = 100;
            });
        }

        private void Executor_EtapaIniciada(object sender, TestStepRunStartedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                var rowGrid = gridPlanoTeste.Where(x => x.TestStepId == e.TestStepRun.TestStepId).FirstOrDefault();
                if(rowGrid != null)
                    modFunction.GetRowIndexByOrdem(grdList, (decimal)rowGrid.Order, "executando","", "", Color.SteelBlue);

                ////verifica se possui filho
                //var filhos = gridPlanoTeste.Where(x => x.OrderParent == rowGrid.Order).ToList();
                //foreach (var filho in filhos)
                //{
                //    modFunction.GetRowIndexByOrdem(grdList, (decimal)filho.Order, "executando", "", "", Color.SteelBlue);
                //}

                Log($"Etapa {e.TestStepRun.Parameters["StepOrder"]} - {e.TestStepRun.TestStepName} iniciada.");
            });
        }

        private void Executor_EtapaFinalizada(object sender, TestStepRunCompletedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                var status = GetResultadoEtapa(e.TestStepRun.Verdict.ToString());
                Color color = status == "passou" ? Color.DarkGreen : Color.DarkRed;

                var resultado = e.TestStepRun.Parameters["Resultado"] == null ? "" : e.TestStepRun.Parameters["Resultado"];

                if( (e.TestStepRun.Parameters["Type"] != null) && 
                    (e.TestStepRun.Parameters["Type"].ToString() != "Delay") && 
                    (e.TestStepRun.Parameters["Type"].ToString() != "IF") && 
                    (resultado != null) &&
                    (resultado.ToString() != ""))
                    Log($"Etapa {e.TestStepRun.Parameters["StepOrder"]} - {e.TestStepRun.TestStepName} resultado: {resultado}.");

                Log($"Etapa {e.TestStepRun.Parameters["StepOrder"]} - {e.TestStepRun.TestStepName} finalizada, duração: {FormatDurationToHMS(e.TestStepRun.Duration)}.");

                var rowGrid = gridPlanoTeste.Where(x => x.TestStepId == e.TestStepRun.TestStepId).FirstOrDefault();
                if (rowGrid != null) 
                    modFunction.GetRowIndexByOrdem(grdList, (decimal)rowGrid.Order, status, resultado.ToString(), FormatDurationToHMS(e.TestStepRun.Duration), color);

                ////verifica se possui filho
                //var filhos = gridPlanoTeste.Where(x => x.OrderParent == rowGrid.Order).ToList();
                //foreach (var filho in filhos)
                //{
                //    modFunction.GetRowIndexByOrdem(grdList, (decimal)filho.Order, status, resultado.ToString(), FormatDurationToHMS(e.TestStepRun.Duration), color);
                //}

                Log($"\\n");



            });
        }

        private void Executor_ResultadoPublicado(object sender, ResultPublishedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                //Log($"Evento resultado recebido {e.ResultTable.Name} iniciado com sucesso");

                //foreach (ResultColumn rc in e.ResultTable.Columns)
                //{
                //    Log(rc.Name);
                //}

                for (int rowIndex = 0; rowIndex < e.ResultTable.Rows; rowIndex++)
                {
                    foreach (ResultColumn rc in e.ResultTable.Columns)
                    {
                        //Log($"Etapa {rc.Name} {e.ResultTable.Name}: {(string)rc.Data.GetValue(rowIndex)}");
                        Log($"Etapa {e.ResultTable.Name}: {(string)rc.Data.GetValue(rowIndex)}");
                    }
                }
            });
        }

        private string GetResultadoEtapa(string resultado)
        {
            switch (resultado)
            {
                case "Pass": return "passou";
                case "Fail": return "falhou";
                case "Error": return "erro";
                default: return "n/a";
            }
        }

        private string FormatDurationToHMS(TimeSpan duration)
        {
            return duration.ToString(@"hh\:mm\:ss");
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            //Verifica se já possui nome
            if(lblNome.Text == "" || lblNome.Text == "Nome")
            {
                MessageBox.Show("Insira um nome válido para o plano de teste antes de iniciar!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblNome.Focus();
                return;
            }

            if (!gridPlanoTeste.Any())
            {
                MessageBox.Show("Não existem etapas para serem executadas", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SavePlanoTeste();

        }

        private async void SavePlanoTeste(bool executarPlano = true)
        {
            planoTesteBuilder = new TestPlanBuilder();

            txtLogs.Clear();

            //Atualiza status para cada linha do grid
            foreach (GridEXRow row in grdList.GetDataRows())
            {
                if (row != null)
                {
                    // Inicia edição
                    row.BeginEdit();

                    // Atualiza valor da célula
                    row.Cells["Status"].Value = "aguardando";
                    row.Cells["Result"].Value = "";
                    row.Cells["Duration"].Value = "00:00:00";

                    // Finaliza edição
                    row.EndEdit();
                }
            }

            //var listiner = new Shared.FileResultListener(txtLogs, SynchronizationContext.Current);
            string folder = Path.Combine($"{_logFilePath}\\Files", "Logs");
            _writer = new StreamWriter(Path.Combine(folder, $"TestPlan_{DateTime.Now:yyyyMMdd_HHmmss}.txt"), append: false, Encoding.UTF8);

            var executionListiner = new ExecutionResultListener();
            executionListiner.TestPlanRunStarted += Executor_PlanoIniciado;
            executionListiner.TestPlanRunCompleted += Executor_PlanoFinalizado;
            executionListiner.TestStepRunStarted += Executor_EtapaIniciada;
            executionListiner.TestStepRunCompleted += Executor_EtapaFinalizada;
            executionListiner.ResultPublished += Executor_ResultadoPublicado;

            // Point to log file to be used.
            SessionLogs.Initialize("console_log.txt");

            etapasPlanoTeste.Clear();

            //var planoTeste = new TestPlanBuilder(lblTestPlanName.Text);
            planoTesteBuilder.CustomName = lblNome.Text;

            ////Rede CAN Teste 
            //var instrumentStep = new DynamicCanFDTestStep(executionListiner);
            //instrumentStep.Name = "CAN";
            //instrumentStep.StepName = "CAN";
            //planoTeste.AddStep(instrumentStep);


            var stepsPai = gridPlanoTeste.Where(x => x.OrderParent == null || x.OrderParent == -1 || x.OrderParent == 0).OrderBy(x => x.Order).ToList();

            foreach (var item in stepsPai)
            {

                if (item.Type.Contains("Python"))
                {
                    var testStep = new DynamicScriptPythonTestStep(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    testStep.StepName = item.StepName;
                    testStep.Resultado = "";
                    testStep.Variavel = item.Variavel;
                    testStep.LocalScript = item.LocalScript;
                    testStep.ArgumentosScript = item.ArgumentosScript;
                    testStep.Executavel = item.Executavel;
                    testStep.DelaySecs = (int?)item.Delay;
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }


                if (item.Type.Contains("Loop"))
                {

                    var testStep = new RepeatStepLoop();
                    var chidrenList = new List<OpenTap.TestStep>();

                    if (item.Count == null)
                        item.Count = 0;

                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    //testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    testStep.Count = (uint)(item.Count == 0 ? 4294967295 : (uint)item.Count);

                    var stepsFilho = gridPlanoTeste.Where(x => x.OrderParent == item.Order).OrderBy(x => x.Order).ToList();
                    if (stepsFilho.Any())
                        chidrenList = GetChildSteps(item.Order, executionListiner);

                    testStep.AdicionarChildSteps(chidrenList);

                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("Paralelo"))
                {
                    var testStep = new ParallelStepCustom();
                    var chidrenList = new List<OpenTap.TestStep>();

                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    //testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";

                    var stepsFilho = gridPlanoTeste.Where(x => x.OrderParent == item.Order).OrderBy(x => x.Order).ToList();
                    if (stepsFilho.Any())
                        chidrenList = GetChildSteps(item.Order, executionListiner);

                    testStep.AdicionarChildSteps(chidrenList);

                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("Delay"))
                {
                    //var testStep = BasicStepFactory.CreateStep(executionListiner, "DelayStep", new Dictionary<string, object> { { "DelaySecs", item.Delay } });
                    //testStep.Name = item.Name;
                    //planoTeste.AddStep(testStep);
                    //continue;


                    var testStep = new DelayStepCustom(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }



                if (item.Type.Contains("Dialog"))
                {
                    var testStep = new DialogStepCustom(executionListiner);
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("IF"))
                {
                    var stepComparador = new TestStepCustom();
                    var etapaComparador = gridPlanoTeste.Where(x => x.Order == item.IdEtapaComparador).FirstOrDefault();

                    if (etapaComparador != null)
                        stepComparador = (TestStepCustom)planoTesteBuilder.GetStepByName(etapaComparador.Name);

                    var testStep = new TestStepIFCustom(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    testStep.EtapaComparada = stepComparador;
                    testStep.OrdemEtapaComparada = (int?)item.IdEtapaComparador;
                    testStep.ValorEsperado = item.ResultadoEsperado;
                    testStep.Operacao = (OperacaoCondicional)item.IdCondicional;
                    testStep.ComparacaoVerdadeira = item.ComparacaoVerdadeira;
                    testStep.ComparacaoFalsa = item.ComparacaoFalsa;
                    testStep.Resultado = "";
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("Instrumento"))
                {
                    var instrumentoSelecionado = instrumentos.Where(x => x.Id == item.IdInstrument).FirstOrDefault();

                    if (instrumentoSelecionado is null)
                        continue;

                    if ((ProtocolEnum)instrumentoSelecionado.Protocol == ProtocolEnum.SCPI)
                    {
                        var instrumentStep = new DynamicTestStep(executionListiner, _visaManager);
                        instrumentStep.PlanTestName = planoTesteBuilder.CustomName;
                        instrumentStep.Description = item.Description;
                        instrumentStep.Type = item.Type;
                        instrumentStep.Name = item.Name;
                        instrumentStep.StepOrder = item.Order;
                        instrumentStep.OrderParent = item.OrderParent;
                        instrumentStep.StepName = item.StepName;
                        instrumentStep.Instrument = instrumentoSelecionado;
                        instrumentStep.CommandName = item.Name;
                        instrumentStep.Resultado = "";
                        instrumentStep.Variavel = item.Variavel;
                        planoTesteBuilder.AddStep(instrumentStep);
                        item.TestStepId = instrumentStep.Id;
                        continue;
                    }

                    if ((ProtocolEnum)instrumentoSelecionado.Protocol == ProtocolEnum.CANFD)
                    {
                        var instrumentStep = new DynamicCanFDTestStep(executionListiner);
                        instrumentStep.PlanTestName = planoTesteBuilder.CustomName;
                        instrumentStep.Description = item.Description;
                        instrumentStep.Type = item.Type;
                        instrumentStep.Name = item.Name;
                        instrumentStep.StepOrder = item.Order;
                        instrumentStep.OrderParent = item.OrderParent;
                        instrumentStep.StepName = item.StepName;
                        instrumentStep.Instrument = instrumentoSelecionado;
                        instrumentStep.CommandName = item.Name;
                        instrumentStep.Resultado = "";
                        instrumentStep.Variavel = item.Variavel;
                        planoTesteBuilder.AddStep(instrumentStep);
                        item.TestStepId = instrumentStep.Id;
                        continue;
                    }

                }

            }

            planoTesteBuilder.Save();

            if (executarPlano)
                ExecutePlanoTeste(executionListiner);
        }

        private List<OpenTap.TestStep> GetChildSteps(decimal? orderParent, ExecutionResultListener executionListiner)
        {
            var list = new List<OpenTap.TestStep>();
            var stepsFilho = gridPlanoTeste.Where(x => x.OrderParent == orderParent).OrderBy(x => x.Order).ToList();

            foreach (var item in stepsFilho)
            {
                Console.WriteLine(item);

                if (item.Type.Contains("Python"))
                {
                    var testStep = new DynamicScriptPythonTestStep(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    testStep.StepName = item.StepName;
                    testStep.Resultado = "";
                    testStep.Variavel = item.Variavel;
                    testStep.LocalScript = item.LocalScript;
                    testStep.ArgumentosScript = item.ArgumentosScript;
                    testStep.Executavel = item.Executavel;
                    testStep.DelaySecs = (int?)item.Delay;
                    //planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    list.Add(testStep);
                    continue;
                }

                //ITestStep testStep = null;
                //var instrumentStep = new DynamicTestStep(listiner);

                if (item.Type.Contains("Loop"))
                {

                    var testStep = new RepeatStepLoop();
                    var chidrenList = new List<OpenTap.TestStep>();

                    if (item.Count == null)
                        item.Count = 0;

                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    //testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    testStep.Count = (uint)(item.Count == 0 ? 4294967295 : (uint)item.Count);

                    var stepsChildren = gridPlanoTeste.Where(x => x.OrderParent == item.Order).OrderBy(x => x.Order).ToList();
                    if (stepsChildren.Any())
                        chidrenList = GetChildSteps(item.Order, executionListiner);

                    testStep.AdicionarChildSteps(chidrenList);
                    item.TestStepId = testStep.Id;
                    list.Add(testStep);
                    continue;
                }

                //if (item.Type.Contains("Paralelo"))
                //{
                //    var testStep = new ParallelStepCustom();
                //    testStep.PlanTestName = planoTesteBuilder.CustomName;
                //    testStep.Description = item.Description;
                //    testStep.Type = item.Type;
                //    testStep.Name = item.Name;
                //    testStep.StepName = item.Name;
                //    testStep.StepOrder = item.Order;
                //    //testStep.DelaySecs = (double)item.Delay;
                //    testStep.Resultado = "";
                //    planoTesteBuilder.AddStep(testStep);
                //    item.TestStepId = testStep.Id;
                //    continue;
                //}



                if (item.Type.Contains("Delay"))
                {
                    //var testStep = BasicStepFactory.CreateStep(executionListiner, "DelayStep", new Dictionary<string, object> { { "DelaySecs", item.Delay } });
                    //testStep.Name = item.Name;
                    //planoTeste.AddStep(testStep);
                    //continue;


                    var testStep = new DelayStepCustom(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    //planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    list.Add(testStep);
                    continue;
                }



                if (item.Type.Contains("Dialog"))
                {
                    var testStep = new DialogStepCustom(executionListiner);
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    //planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    list.Add(testStep);
                    continue;
                }

                if (item.Type.Contains("IF"))
                {
                    var stepComparador = new TestStepCustom();
                    var etapaComparador = gridPlanoTeste.Where(x => x.Order == item.IdEtapaComparador).FirstOrDefault();

                    if (etapaComparador != null)
                        stepComparador = (TestStepCustom)planoTesteBuilder.GetStepByName(etapaComparador.Name);

                    var testStep = new TestStepIFCustom(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.StepName;
                    testStep.StepOrder = item.Order;
                    testStep.OrderParent = item.OrderParent;
                    testStep.EtapaComparada = stepComparador;
                    testStep.OrdemEtapaComparada = (int?)item.IdEtapaComparador;
                    testStep.ValorEsperado = item.ResultadoEsperado;
                    testStep.Operacao = (OperacaoCondicional)item.IdCondicional;
                    testStep.ComparacaoVerdadeira = item.ComparacaoVerdadeira;
                    testStep.ComparacaoFalsa = item.ComparacaoFalsa;
                    testStep.Resultado = "";
                    //planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    list.Add(testStep);
                    continue;
                }

                if (item.Type.Contains("Instrumento"))
                {
                    var instrumentoSelecionado = instrumentos.Where(x => x.Id == item.IdInstrument).FirstOrDefault();

                    if (instrumentoSelecionado is null)
                        continue;

                    if ((ProtocolEnum)instrumentoSelecionado.Protocol == ProtocolEnum.SCPI)
                    {
                        var instrumentStep = new DynamicTestStep(executionListiner, _visaManager);
                        instrumentStep.PlanTestName = planoTesteBuilder.CustomName;
                        instrumentStep.Description = item.Description;
                        instrumentStep.Type = item.Type;
                        instrumentStep.Name = item.Name;
                        instrumentStep.StepOrder = item.Order;
                        instrumentStep.OrderParent = item.OrderParent;
                        instrumentStep.StepName = item.StepName;
                        instrumentStep.Instrument = instrumentoSelecionado;
                        instrumentStep.CommandName = item.Name;
                        instrumentStep.Resultado = "";
                        instrumentStep.Variavel = item.Variavel;
                        item.TestStepId = instrumentStep.Id;
                        // planoTesteBuilder.AddStep(instrumentStep);
                        list.Add(instrumentStep);
                        continue;
                    }

                    if ((ProtocolEnum)instrumentoSelecionado.Protocol == ProtocolEnum.CANFD)
                    {
                        var instrumentStep = new DynamicCanFDTestStep(executionListiner);
                        instrumentStep.PlanTestName = planoTesteBuilder.CustomName;
                        instrumentStep.Description = item.Description;
                        instrumentStep.Type = item.Type;
                        instrumentStep.Name = item.Name;
                        instrumentStep.StepOrder = item.Order;
                        instrumentStep.OrderParent = item.OrderParent;
                        instrumentStep.StepName = item.StepName;
                        instrumentStep.Instrument = instrumentoSelecionado;
                        instrumentStep.CommandName = item.Name;
                        instrumentStep.Resultado = "";
                        instrumentStep.Variavel = item.Variavel;
                        // planoTesteBuilder.AddStep(instrumentStep);
                        item.TestStepId = instrumentStep.Id;
                        list.Add(instrumentStep);
                        continue;
                    }

                }
            }

            return list;
        }

        private async void SavePlanoTeste_old(bool executarPlano = true)
        {
            planoTesteBuilder = new TestPlanBuilder();

            txtLogs.Clear();

            //Atualiza status para cada linha do grid
            foreach (GridEXRow row in grdList.GetDataRows())
            {
                if (row != null)
                {
                    // Inicia edição
                    row.BeginEdit();

                    // Atualiza valor da célula
                    row.Cells["Status"].Value = "aguardando";
                    row.Cells["Result"].Value = "";
                    row.Cells["Duration"].Value = "00:00:00";

                    // Finaliza edição
                    row.EndEdit();
                }
            }

            //var listiner = new Shared.FileResultListener(txtLogs, SynchronizationContext.Current);
            string folder = Path.Combine($"{_logFilePath}\\Files", "Logs");
            _writer = new StreamWriter(Path.Combine(folder, $"TestPlan_{DateTime.Now:yyyyMMdd_HHmmss}.txt"), append: false, Encoding.UTF8);

            var executionListiner = new ExecutionResultListener();
            executionListiner.TestPlanRunStarted += Executor_PlanoIniciado;
            executionListiner.TestPlanRunCompleted += Executor_PlanoFinalizado;
            executionListiner.TestStepRunStarted += Executor_EtapaIniciada;
            executionListiner.TestStepRunCompleted += Executor_EtapaFinalizada;
            executionListiner.ResultPublished += Executor_ResultadoPublicado;

            // Point to log file to be used.
            SessionLogs.Initialize("console_log.txt");

            etapasPlanoTeste.Clear();

            //var planoTeste = new TestPlanBuilder(lblTestPlanName.Text);
            planoTesteBuilder.CustomName = lblNome.Text;

            ////Rede CAN Teste 
            //var instrumentStep = new DynamicCanFDTestStep(executionListiner);
            //instrumentStep.Name = "CAN";
            //instrumentStep.StepName = "CAN";
            //planoTeste.AddStep(instrumentStep);


            foreach (var item in gridPlanoTeste)
            {
                Console.WriteLine(item);

                //ITestStep testStep = null;
                //var instrumentStep = new DynamicTestStep(listiner);

                if (item.Type.Contains("Loop"))
                {

                    var testStep = new RepeatStepCustom();
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.Name;
                    testStep.StepOrder = item.Order;
                    //testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("Paralelo"))
                {
                    var testStep = new ParallelStepCustom();
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.Name;
                    testStep.StepOrder = item.Order;
                    //testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }



                if (item.Type.Contains("Delay"))
                {
                    //var testStep = BasicStepFactory.CreateStep(executionListiner, "DelayStep", new Dictionary<string, object> { { "DelaySecs", item.Delay } });
                    //testStep.Name = item.Name;
                    //planoTeste.AddStep(testStep);
                    //continue;


                    var testStep = new DelayStepCustom(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.Name;
                    testStep.StepOrder = item.Order;
                    testStep.DelaySecs = (double)item.Delay;
                    testStep.Resultado = "";
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                

                if (item.Type.Contains("Dialog"))
                {
                    var testStep = new DialogStepCustom(executionListiner);
                    testStep.Name = item.Name;
                    testStep.StepName = item.Name;
                    testStep.StepOrder = item.Order;
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("IF"))
                {
                    var stepComparador = new TestStepCustom();
                    var etapaComparador = gridPlanoTeste.Where(x => x.Order == item.IdEtapaComparador).FirstOrDefault();

                    if (etapaComparador != null)
                        stepComparador = (TestStepCustom)planoTesteBuilder.GetStepByName(etapaComparador.Name);

                    var testStep = new TestStepIFCustom(executionListiner);
                    testStep.PlanTestName = planoTesteBuilder.CustomName;
                    testStep.Description = item.Description;
                    testStep.Type = item.Type;
                    testStep.Name = item.Name;
                    testStep.StepName = item.Name;
                    testStep.StepOrder = item.Order;
                    testStep.EtapaComparada = stepComparador;
                    testStep.OrdemEtapaComparada = (int?)item.IdEtapaComparador;
                    testStep.ValorEsperado = item.ResultadoEsperado;
                    testStep.Operacao = (OperacaoCondicional)item.IdCondicional;
                    testStep.ComparacaoVerdadeira = item.ComparacaoVerdadeira;
                    testStep.ComparacaoFalsa = item.ComparacaoFalsa;
                    testStep.Resultado = "";
                    planoTesteBuilder.AddStep(testStep);
                    item.TestStepId = testStep.Id;
                    continue;
                }

                if (item.Type.Contains("Instrumento"))
                {
                    var instrumentoSelecionado = instrumentos.Where(x => x.Id == item.IdInstrument).FirstOrDefault();

                    if (instrumentoSelecionado is null)
                        continue;

                    if ((ProtocolEnum)instrumentoSelecionado.Protocol == ProtocolEnum.SCPI)
                    {
                        var instrumentStep = new DynamicTestStep(executionListiner, _visaManager);
                        instrumentStep.PlanTestName = planoTesteBuilder.CustomName;
                        instrumentStep.Description = item.Description;
                        instrumentStep.Type = item.Type;
                        instrumentStep.Name = item.Name;
                        instrumentStep.StepOrder = item.Order;
                        instrumentStep.StepName = item.StepName;
                        instrumentStep.Instrument = instrumentoSelecionado;
                        instrumentStep.CommandName = item.Name;
                        instrumentStep.Resultado = "";
                        instrumentStep.Variavel = item.Variavel;
                        planoTesteBuilder.AddStep(instrumentStep);
                        item.TestStepId = instrumentStep.Id;
                        continue;
                    }

                    if ((ProtocolEnum)instrumentoSelecionado.Protocol == ProtocolEnum.CANFD)
                    {
                        var instrumentStep = new DynamicCanFDTestStep(executionListiner);
                        instrumentStep.PlanTestName = planoTesteBuilder.CustomName;
                        instrumentStep.Description = item.Description;
                        instrumentStep.Type = item.Type;
                        instrumentStep.Name = item.Name;
                        instrumentStep.StepOrder = item.Order;
                        instrumentStep.StepName = item.StepName;
                        instrumentStep.Instrument = instrumentoSelecionado;
                        instrumentStep.CommandName = item.Name;
                        instrumentStep.Resultado = "";
                        instrumentStep.Variavel = item.Variavel;
                        planoTesteBuilder.AddStep(instrumentStep);
                        item.TestStepId = instrumentStep.Id;
                        continue;
                    }

                }

            }



            planoTesteBuilder.Save();

            if(executarPlano)
                ExecutePlanoTeste(executionListiner);
        }

        private async void ExecutePlanoTeste(ExecutionResultListener executionListiner)
        {
            var totalRow = grdList.RowCount;
            progressValueIncrement = 100 / (totalRow == 0 ? 1 : totalRow);
            progressBarDuration.Minimum = 0;
            progressBarDuration.Maximum = 100;
            progressBarDuration.ShowPercentage = false;

            timeSpanTotal = TimeSpan.Zero;
            stopwatchTotal.Reset();

            txtLogs.AppendText(Environment.NewLine);

            btnHistorico.Visible = true;
            btnVisualizar.Visible = true;

            //txtLogs.AppendText("Configuração finalizada..." + Environment.NewLine);

            await Task.Run(() =>
            {
                if (!stopwatchTotal.IsRunning)
                    stopwatchTotal.Start();

                stopExecution = false;

                try
                {
                    //planoTeste.Execute(listiner);
                    planoTesteBuilder.Execute(executionListiner);
                }
                catch (OperationCanceledException)
                {
                    Log($"Plano de teste cancelado.");
                    stopExecution = true;
                    stopwatchTotal.Stop();

                    var time = stopwatchTotal.Elapsed;
                    lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);
                }
                catch (Exception ex)
                {
                    Log($"Erro ao executar o plano de teste: {ex.Message}.");
                    stopExecution = true;
                    stopwatchTotal.Stop();

                    var time = stopwatchTotal.Elapsed;
                    lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);
                }

            });

            // After the TestPlan has been run Macros, if used, can be expanded.
            SessionLogs.Rename(EngineSettings.Current.SessionLogPath.Expand(date: DateTime.Now));
        }

        private void btnStop_Click(object sender, EventArgs e)
        {

            if (planoTesteBuilder.IsRunning)
                planoTesteBuilder.Stop();

            stopExecution = true;
            stopwatchTotal.Stop();

            var time = stopwatchTotal.Elapsed;
            lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);
            //progressBarDuration.Value = 100;


            //stopExecution = true;
            //executingPlan = false;
            //executingPlanChildren = false;
            //stopwatchTotal.Stop();

            //foreach (Stopwatch stopWatch in stopwatchGridThread)
            //{
            //    if (stopWatch == null) continue;
            //    stopWatch.Stop();
            //}

            //foreach (Stopwatch stopWatch in stopwatchChildGridThread)
            //{
            //    if (stopWatch == null) continue;
            //    stopWatch.Stop();
            //}



            //foreach (Thread thread in Threads)
            //{
            //    if (thread == null) continue;
            //    if (thread.ThreadState == System.Threading.ThreadState.Running ||
            //        thread.ThreadState == System.Threading.ThreadState.Stopped ||
            //        thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
            //        thread.Abort();
            //        //thread.Interrupt();
            //}

            //foreach (Thread thread in ThreadsChildren)
            //{
            //    if (thread == null) continue;
            //    if (thread.ThreadState == System.Threading.ThreadState.Running ||
            //        thread.ThreadState == System.Threading.ThreadState.Stopped ||
            //        thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
            //        thread.Abort();
            //    //thread.Interrupt();
            //}

            //foreach (GridEXRow row in grdList.GetDataRows())
            //{
            //    if (row.Cells["Result"].Text == "Pass/Fail")
            //    {
            //        row.Cells["Result"].Text = "Stoped";
            //        row.Cells["Result"].FormatStyle = new GridEXFormatStyle() { FontBold = TriState.True, ForeColor = Color.DarkRed };
            //    }          
            //}

        }
               

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //stopExecution = true;
            //executingPlan = false;
            //executingPlanChildren = false;
            //stopwatchTotal.Stop();

            //foreach (Stopwatch stopWatch in stopwatchGridThread)
            //{
            //    if (stopWatch == null) continue;
            //    stopWatch.Stop();
            //}

            //foreach (Stopwatch stopWatch in stopwatchChildGridThread)
            //{
            //    if (stopWatch == null) continue;
            //    stopWatch.Stop();
            //}

            //foreach (Thread thread in Threads)
            //{
            //    if (thread == null) continue;
            //    if (thread.ThreadState == System.Threading.ThreadState.Running ||
            //        thread.ThreadState == System.Threading.ThreadState.Stopped ||
            //        thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
            //        thread.Abort();
            //        //thread.Interrupt();
            //}

            //ResetGridExecution();
        }

        private async Task ExecuteStep(TestPlanAddStepModel item, int index)
        {

        }

        private void trvMain_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            //e.Cancel = true;
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var nodeSelected = trvMain.SelectedNode;

            if (nodeSelected == null) return;

            if (nodeSelected.Parent != null)
            {
                if (nodeSelected.Parent != null && nodeSelected.Parent.Text.TrimEnd() == "Básicos")
                {
                    MessageBox.Show("Não é possível remover operações básicas", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (nodeSelected.Parent.Text.TrimEnd() != "Instrumentos" && nodeSelected.Parent == trvMain.SelectedNode.Parent)
                {
                    MessageBox.Show("Edite o instrumento para remover comandos!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show($"Deseja realmente excluir o {(trvMain.SelectedNode.Parent.Parent != null ? "comando" : "instrumento")} {trvMain.SelectedNode.Text}?", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                 
                    if (nodeSelected.Parent != null && nodeSelected.Parent.Text.TrimEnd() == "Instrumentos")
                    {
                        _instrumentService.Delete(trvMain.SelectedNode.Name);
                        modFunction.RemoveNode(trvMain.Nodes, trvMain.SelectedNode, instrumentos);
                        //MessageBox.Show("Instrumento excluído com sucesso!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        trvMain.Update();
                        trvMain.Refresh();
                        //trvMain.ExpandAll();
                        //trvMain.CollapseAll();
                        return;
                    }

                    MessageBox.Show("Não foi possível remover o item selecionado!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var nodeSelected = trvMain.SelectedNode;

            if (nodeSelected == null) return;

            if(nodeSelected.Text.Trim() == "Delay" || nodeSelected.Text.Trim() == "IF")
            {
                MessageBox.Show("Não é possível editar um comando básico!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (nodeSelected.Text.Trim() == "Básicos" || nodeSelected.Text.Trim() == "Instrumentos")
            {
                MessageBox.Show("Não é possível editar este item!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            //Atualiza instrumento
            if (nodeSelected.Parent != null && nodeSelected.Parent.Text.TrimEnd() == "Instrumentos")
            {
                var form = new frmCadastroInstrumento(_instrumentService, _visaManager);
                form._instrumentId = nodeSelected.Name;
                form.ShowDialog();

                instrumentos = _instrumentService.GetAll();
                var nodeInstrument = modFunction.GetNodeByText(trvMain.Nodes, "Instrumentos");

                Console.WriteLine(instrumentos);

                foreach (var item in instrumentos)
                {
                    var node = modFunction.GetNodeByName(nodeInstrument.Nodes, $"{item.Id}");
                    if (nodeInstrument.Nodes.Contains(node))
                        nodeInstrument.Nodes.Remove(node);

                    TreeNode rootInstrumentCommand = nodeInstrument.Nodes.Add(item.Id.ToString(), $"{item.Name}");

                    if (!item.Commands.Any())
                        continue;

                    foreach (var comando in item.Commands)
                    {

                        if (comando.Name is null || comando.Command is null)
                            continue;

                        rootInstrumentCommand.Nodes.Add(item.Id.ToString(), $"{comando.Name}");
                    }

                }
                //trvMain.ExpandAll();
                //trvMain.CollapseAll();

                return;


                //var node = modFunction.GetNodeByName(trvMain.Nodes, e.Node.Name);
                //node.Text = textInfo.ToTitleCase($"{instrument.Instrument.Name.ToLower()} - {instrument.Instrument.Identifier.ToLower()}");

            }
        }

        private void ShowDelayAddStep(GridEXRow row)
        {

            //var item = gridPlanoTeste.Where(x => x.Order == (decimal)row.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            //if (item == null) return;

            //var frm = new frmTestPlanAddDelayStep(item);
            //frm.ShowDialog();

            //if (frm.ExisistData == false) return;

            //grdList.Row = row.RowIndex;
            //grdList.SetValue("Description", item.Description);
            //grdList.SetValue("Delay", item.Delay);

        }

        private void grdList_RowDoubleClick(object sender, RowActionEventArgs e)
        {
            // Verifica se foi pressionado uma Célula Válida
            if (grdList.CurrentColumn == null)
                return;

            // Verifica o Tipo de Operação
            switch (grdList.CurrentColumn.Key)
            {
                case "Delete":
                    if (MessageBox.Show($"Deseja realmente excluir a etapa: {grdList.CurrentRow.Cells["order"].Value.ToString()}", "Mensagem", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        var etapa = gridPlanoTeste.Where(x => x.Order == (decimal)grdList.CurrentRow.Cells["order"].Value).FirstOrDefault();

                        var etapasFilha = gridPlanoTeste.Where(x => x.OrderParent == etapa.Order).ToList();
                        foreach (var itemFilha in etapasFilha)
                        {
                            var etapaFilha = gridPlanoTeste.Where(x => x.Order == itemFilha.Order).FirstOrDefault();

                            var etapasNeta = gridPlanoTeste.Where(x => x.OrderParent == etapaFilha.Order).ToList();
                            foreach (var itemNeta in etapasNeta)
                            {
                                var etapaNeta = gridPlanoTeste.Where(x => x.Order == itemNeta.Order).FirstOrDefault();
                                //Exclui etapa neta
                                if (etapaNeta != null)
                                    gridPlanoTeste.Remove(etapaNeta);
                            }

                            //Exclui etapa filha
                            if (etapaFilha != null)
                                gridPlanoTeste.Remove(etapaFilha);
                        }

                        //Exclui etapa 
                        if (etapa != null)
                            gridPlanoTeste.Remove(etapa);

                        //grdList.CurrentRow.Delete();
                        //if (grdList.RowCount == 0)
                        //{
                        //    grdList.Refresh();
                        //    return;
                        //}

                        //var order = 1;

                        //foreach (GridEXRow row in grdList.GetDataRows())
                        //{
                        //    grdList.Row = row.RowIndex;
                        //    grdList.SetValue("Order", order.ToString());
                        //    grdList.CurrentRow.Cells["Order"].Text = order.ToString();
                        //    //row.Cells["Order"].Text = order.ToString();
                        //    order++;
                        //}

                        //order = 1;
                        //for (int i = 0; i < gridPlanoTeste.Count; i++)
                        //{
                        //    gridPlanoTeste[i].Order = order;
                        //   // dataGrid[i].Order = order;
                        //    order++;
                        //}

                        //GridEXSortKey sortKey;
                        //GridEXColumn column;
                        //grdList.RootTable.SortKeys.Clear();
                        //column = grdList.RootTable.Columns["Order"];
                        //sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
                        //grdList.RootTable.SortKeys.Add(sortKey);
                        //grdList.Refetch();
                        FormatGrid();

                        
                    }

                    break;
                //case "Settings":

                //    //if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.Command.ToString())
                //    //{
                //    //    ShowCommandAddStep(new Guid(grdList.CurrentRow.Cells["IdCommand"].Value.ToString()), grdList.CurrentRow);
                //    //}

                //    if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.Delay.ToString())
                //    {
                //        ShowDelayAddStep(grdList.CurrentRow);
                //    }

                //    if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.IF.ToString())
                //    {
                //        ShowIFAddStep(grdList.CurrentRow);
                //    }

                //    if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.Dialog.ToString())
                //    {
                //        ShowDialogAddStep(grdList.CurrentRow);
                //    }








                //    //switch (grdList.CurrentRow.Cells["Type"].Value.ToString())
                //    //{
                //    //    case "Command": 
                //    //        break;
                //    //    default:
                //    //        break;
                //    //}







                //    break;
                //    //case "settings":
                //    //    VisualizarDocumentoBD(grdArquivo.CurrentRow.Cells["arquivo"].Value.ToString(), grdArquivo.CurrentRow.Cells["extensao"].Value.ToString());
                //    //    break;
            }
        }

        private void lblTestPlanName_DoubleClick(object sender, EventArgs e)
        {
            lblTestPlanName.Visible = false;
            txtTestPlanName.Visible = true;
            txtTestPlanName.Text = lblTestPlanName.Text;
        }

        private void lblTestPlanDescription_DoubleClick(object sender, EventArgs e)
        {
            lblTestPlanDescription.Visible = false;
            txtTestPlanDescription.Visible = true;
            txtTestPlanDescription.Text = lblTestPlanDescription.Text;
        }

        private void txtTestPlanName_Leave(object sender, EventArgs e)
        {
            txtTestPlanName.Visible = false;
            lblTestPlanName.Visible = true;
            lblTestPlanName.Text = txtTestPlanName.Text;
        }

        private void txtTestPlanDescription_Leave(object sender, EventArgs e)
        {
            txtTestPlanDescription.Visible = false;
            lblTestPlanDescription.Visible = true;
            lblTestPlanDescription.Text = txtTestPlanDescription.Text;
        }

        public void hidePanelSettingsStep()
        {

            if (panelSettingStep.Visible == true)
            {
                panelSettingStep.Visible = false;
                panelTestPlanExecution.Size = new Size(panelTestPlanExecution.Width + panelSettingStep.Width + 10, panelTestPlanExecution.Height);
                grdList.ScrollBars = ScrollBars.Both;
                grdList.ColumnAutoResize = true;
                grdList.Update();
                grdList.Refresh();
                return;
            }
        }

        public void showPanelSettingsStep()
        {
            if (panelSettingStep.Visible == false)
            {
                panelTestPlanExecution.Size = new Size(panelTestPlanExecution.Width - panelSettingStep.Width - 10, panelTestPlanExecution.Height);
                panelSettingStep.Visible = true;
                grdList.ScrollBars = ScrollBars.Both;
                grdList.ColumnAutoResize = false;
                grdList.Update();
                grdList.Refresh();
                return;
            }
        }

        private void grdList_Click(object sender, EventArgs e)
        {
            if (grdList.CurrentColumn == null || grdList.CurrentColumn.Key == "Delete") return;
            panelSettingStep.Tag = grdList.CurrentRow.Position;
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).LastOrDefault();

            if (item == null) return;

            //if (item.ConditionalsIF == null)
            //    item.ConditionalsIF = new List<TestPlanAddStepSettingsConditionalIFModel>();

            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Python")
                modFunction.AddControl(panelSettingStep, new usrPythonSettingsStep(item.StepName,
                                                                                  item.Description,
                                                                                  item.Delay,
                                                                                  Guid.Empty,  //item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
                                                                                  grdList,
                                                                                  item.Order,
                                                                                  item.OrderParent ?? -1,
                                                                                  item.LocalScript,
                                                                                  item.ArgumentosScript,
                                                                                  item.Executavel, 
                                                                                  item.Variavel));

            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Delay")
                modFunction.AddControl(panelSettingStep, new usrDelaySettingsStep(item.StepName,
                                                                                  item.Description,
                                                                                  item.Delay,
                                                                                  Guid.Empty,  //item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
                                                                                  grdList,
                                                                                  item.Order,
                                                                                  item.OrderParent ?? -1
                                                                                  ));

            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Loop")
                modFunction.AddControl(panelSettingStep, new usrLoopSettingsStep(item.StepName,
                                                                                 item.Description,
                                                                                 item.Delay,
                                                                                 Guid.Empty,  //item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
                                                                                 grdList,
                                                                                 item.Order,
                                                                                 item.OrderParent ?? -1,
                                                                                 item.Count
                                                                                 ));

            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Paralelo")
                modFunction.AddControl(panelSettingStep, new usrParaleloSettingsStep(item.StepName, 
                                                                                     item.Description,
                                                                                     item.Delay,
                                                                                     Guid.Empty,  //item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
                                                                                     grdList,
                                                                                     item.Order,
                                                                                     item.OrderParent ?? -1
                                                                                     ));


            if ((string)grdList.CurrentRow.Cells["Type"].Value == "IF")
                modFunction.AddControl(panelSettingStep, new usrIFSettingsStep(item.Description,
                                                                               item.Delay,
                                                                               item.IdEtapaComparador,
                                                                               grdList,
                                                                               item.Order,
                                                                               item.IdCondicional,
                                                                               item.ResultadoEsperado,
                                                                               item.ComparacaoVerdadeira,
                                                                               item.ComparacaoFalsa));

            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Instrumento")
            {
                var instrumentoSelecionado = instrumentos.Where(x => x.Id == item.IdInstrument).FirstOrDefault();

                if (instrumentoSelecionado is null)
                    return;

                modFunction.AddControl(panelSettingStep, new usrCommandSettingsStep(item.StepName == "" ? item.Name : item.StepName,
                                                                                   item.Description,
                                                                                   item.Delay, 
                                                                                   null,
                                                                                   item.Name, 
                                                                                   instrumentoSelecionado,
                                                                                   item.Order,
                                                                                   item.OrderParent ?? -1,
                                                                                   item.Variavel,
                                                                                   grdList));


            }
               



            //if ((string)grdList.CurrentRow.Cells["Type"].Value == "Dialog")
            //    modFunction.AddControl(panelSettingStep, new usrDialogSettingsStep(item.Name,
            //                                                                      item.Delay,
            //                                                                      item.Timeout,
            //                                                                      item.DialogTitle,
            //                                                                      item.DialogMessage,
            //                                                                      item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
            //                                                                      item.IfYesOkDialog,
            //                                                                      item.IfNoCancelDialog,
            //                                                                      item.DialogResponse,
            //                                                                      grdList,
            //                                                                      item.Order,
            //                                                                      item.OrderParent));


            showPanelSettingsStep();
        }

        private void panelSettingStep_VisibleChanged(object sender, EventArgs e)
        {
            if (panelSettingStep.Visible) return;

            int rowIndex = panelSettingStep.Tag == null ? -1 : (int)panelSettingStep.Tag;
            if (rowIndex == -1) return;
            Control.ControlCollection controls = panelSettingStep.Controls;

            foreach (Control usrControl in controls)
            {
                if (usrControl is not Control) continue;

                if (usrControl.Name == "usrPythonSettingsStep") SaveStepSettingsPythonControl(rowIndex, usrControl);

                if (usrControl.Name == "usrLoopSettingsStep") SaveStepSettingsLoopControl(rowIndex, usrControl);

                if (usrControl.Name == "usrParaleloSettingsStep") SaveStepSettingsParaleloControl(rowIndex, usrControl);

                if (usrControl.Name == "usrDelaySettingsStep") SaveStepSettingsDelayControl(rowIndex, usrControl);

                if (usrControl.Name == "usrIFSettingsStep") SaveStepSettingsIFControl(rowIndex, usrControl);

                if (usrControl.Name == "usrCommandSettingsStep") SaveStepSettingsCommandControl(rowIndex, usrControl);



                //if (usrControl.Name == "usrDialogSettingsStep") SaveStepSettingsDialogControl(rowIndex, usrControl);

            }

            panelSettingStep.Controls.Clear();

        }

        private void SaveStepSettingsPythonControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
           
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtNome")
                {
                    item.StepName = inputControls.Text;
                    grdList.SetValue("StepName", item.StepName);
                }

                if (name == "txtDescription")
                {
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtDelay")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Delay = (decimal)inputTxt.Value;
                    grdList.SetValue("Delay", item.Delay);
                }

                if (name == "txtLocalScript")
                {
                    item.LocalScript = inputControls.Text;
                    grdList.SetValue("LocalScript", item.LocalScript);
                }

                if (name == "txtArgumentoScript")
                {
                    item.ArgumentosScript = inputControls.Text;
                    grdList.SetValue("ArgumentosScript", item.ArgumentosScript);
                }

                if (name == "txtExecutavel")
                {
                    item.Executavel = inputControls.Text;
                    grdList.SetValue("Executavel", item.Executavel);
                }

                if (name == "txtVariavel")
                {
                    item.Variavel = inputControls.Text;
                    grdList.SetValue("Variavel", item.Variavel);
                }

                if (name == "cboConditionalParent")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                    item.OrderParent = orderParent;

                    
                }

            }

            FormatGrid();
        }

        private void SaveStepSettingsDelayControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
            //GridEXRow gridRow = grdList.GetRow(rowIndex - 1);
            //grdList.Row = rowIndex;

            //GridEXRow gridRow = grdList.GetRow(currentRowUpdateStep.RowIndex);
            //grdList.Row = rowIndex;

            //var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)gridRow.Cells["Order"].Value).FirstOrDefault();
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            //grdList.Row = rowIndex;

            //foreach (GridEXRow row in grdList.GetRows())
            //{
            //    if (row.AbsolutePosition == rowIndex)
            //        grdList.Row = row.RowIndex;

            //    //if ((decimal)row.Cells["Order"].Value == item.Order)
            //    //    grdList.Row = row.RowIndex;
            //}

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtNome")
                {
                    item.StepName = inputControls.Text;
                    grdList.SetValue("StepName", item.StepName);
                }

                if (name == "txtDescription")
                {
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtDelay")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Delay = (decimal)inputTxt.Value;
                    grdList.SetValue("Delay", item.Delay);
                }

                if (name == "cboConditionalParent")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                    item.OrderParent = orderParent;

                    //if (item.IsUpdate)
                    //{
                    //    if (item.OrderParent != -1)
                    //        grdList.SetValue("OrderParent", item.OrderParent);

                    //    //continue;
                    //}

                    //if (item.OrderParent != -1)
                    //{
                    //    var listOrderParent = new List<decimal>();
                    //    foreach (GridEXRow row in grdList.GetDataRows())
                    //    {
                    //        if ((decimal)row.Cells["Order"].Value == item.Order)
                    //            continue;

                    //        if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                    //            listOrderParent.Add((decimal)row.Cells["Order"].Value);
                    //    }

                    //    decimal childOrder = (decimal)(listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max());
                    //    childOrder += (decimal)0.1;

                    //    grdList.SetValue("OrderParent", item.OrderParent);
                    //    grdList.SetValue("Order", childOrder);
                    //    item.Order = childOrder;
                    //    item.IsUpdate = true;

                    //}

                    //grdList.Update();
                    //grdList.Refresh();

                    //var instrument = new List<InstrumentModel>();
                    //var instrumentCommands = new List<List<InstrumentCommandBase>>();
                    //var commands = new List<InstrumentCommandBase>();

                    //instrument = item.Instruments;
                    //instrumentCommands = instrument.Select(x => x.InstrumentCommands).ToList();

                    //foreach (var itemCommands in instrumentCommands)
                    //{
                    //    foreach (var command in itemCommands)
                    //    {
                    //        commands.Add(command);
                    //    }
                    //}

                    //UIComboBox inputCombo = (UIComboBox)inputControls;

                    //var idCommandParent = inputCombo.SelectedIndex == -1 ? Guid.Empty : new Guid(inputCombo.SelectedValue.ToString());
                    //item.CommandParent = commands.Where(x => x.Id == idCommandParent).FirstOrDefault();
                    ////grdList.SetValue("IdPartent", item.idCommandParent);
                }

            }

            //GridEXSortKey sortKey;
            //GridEXColumn column;
            //grdList.RootTable.SortKeys.Clear();
            //column = grdList.RootTable.Columns["Order"];
            //sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            //grdList.RootTable.SortKeys.Add(sortKey);
            //grdList.Refetch();
            //panelSettingStep.Controls.Clear();
            //ResizePanelExecution();

            FormatGrid();
        }

        private void SaveStepSettingsLoopControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtNome")
                {
                    item.StepName = inputControls.Text;
                    grdList.SetValue("StepName", item.StepName);
                }

                if (name == "txtNumeroVezes")
                {
                    if (short.TryParse(inputControls.Text, out short parsedValue))
                    {
                        item.Count = (uint?)parsedValue;
                    }
                    else
                    {
                        item.Count = null; // Handle invalid input gracefully  
                    }
                    //grdList.SetValue("StepName", item.Count);
                }


                if (name == "txtDescription")
                {
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtDelay")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Delay = (decimal)inputTxt.Value;
                    grdList.SetValue("Delay", item.Delay);
                }

                if (name == "cboConditionalParent")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                    item.OrderParent = orderParent;


                    

                    //if (item.IsUpdate)
                    //{
                    //    if (item.OrderParent != -1)
                    //        grdList.SetValue("OrderParent", item.OrderParent);

                    //    continue;
                    //}

                    //if (item.OrderParent != -1)
                    //{
                    //    var listOrderParent = new List<decimal>();
                    //    foreach (GridEXRow row in grdList.GetDataRows())
                    //    {
                    //        if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                    //            listOrderParent.Add((decimal)row.Cells["Order"].Value);
                    //    }

                    //    decimal childOrder = (decimal)(listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max());
                    //    childOrder += (decimal)0.1;

                    //    grdList.SetValue("OrderParent", item.OrderParent);
                    //    grdList.SetValue("Order", childOrder);
                    //    item.Order = childOrder;
                    //    item.IsUpdate = true;

                    //}
                }

            }

            FormatGrid();
        }

        private void SaveStepSettingsParaleloControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtNome")
                {
                    item.StepName = inputControls.Text;
                    grdList.SetValue("StepName", item.StepName);
                }

                if (name == "txtDescription")
                {
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtDelay")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Delay = (decimal)inputTxt.Value;
                    grdList.SetValue("Delay", item.Delay);
                }

                if (name == "cboConditionalParent")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                    item.OrderParent = orderParent;

                    //if (item.IsUpdate)
                    //{
                    //    if (item.OrderParent != -1)
                    //        grdList.SetValue("OrderParent", item.OrderParent);

                    //    continue;
                    //}

                    //if (item.OrderParent != -1)
                    //{
                    //    var listOrderParent = new List<decimal>();
                    //    foreach (GridEXRow row in grdList.GetDataRows())
                    //    {
                    //        if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                    //            listOrderParent.Add((decimal)row.Cells["Order"].Value);
                    //    }

                    //    decimal childOrder = (decimal)(listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max());
                    //    childOrder += (decimal)0.1;

                    //    grdList.SetValue("OrderParent", item.OrderParent);
                    //    grdList.SetValue("Order", childOrder);
                    //    item.Order = childOrder;
                    //    item.IsUpdate = true;

                    //}
                }

            }

            //GridEXSortKey sortKey;
            //GridEXColumn column;
            //grdList.RootTable.SortKeys.Clear();
            //column = grdList.RootTable.Columns["Order"];
            //sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            //grdList.RootTable.SortKeys.Add(sortKey);
            //grdList.Refetch();
            //panelSettingStep.Controls.Clear();
            //ResizePanelExecution();

            FormatGrid();
        }

        private void SaveStepSettingsIFControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);

            //var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "grpSettings" || name == "grpConditional")
                {
                    foreach (Control childControls in inputControls.Controls)
                    {
                        var nameChild = childControls.Name;
                        var inputPrefixChild = childControls.Name.Substring(0, 3);
                        if (inputPrefixChild == "lbl" || inputPrefixChild == "btn") continue;


                        if (nameChild == "txtDescription")
                        {
                            item.Description = childControls.Text;
                            grdList.SetValue("Description", item.Description);
                        }

                        if (nameChild == "txtDelay")
                        {
                            NumericEditBox inputTxt = (NumericEditBox)childControls;
                            item.Delay = (decimal)inputTxt.Value;
                            grdList.SetValue("Delay", item.Delay);
                        }

                        if (nameChild == "txtResultadoEsperado")
                        {
                            item.ResultadoEsperado = childControls.Text;
                            grdList.SetValue("ResultadoEsperado", item.ResultadoEsperado);
                        }

                        if (nameChild == "cboEtapaComparador")
                        {
                            UIComboBox inputCombo = (UIComboBox)childControls;
                            var idEtapaComparador = (decimal)(inputCombo.SelectedIndex == -1 ? -1 : Convert.ToDecimal(inputCombo.SelectedValue));
                            item.IdEtapaComparador = idEtapaComparador;

                            if (item.IsUpdate)
                            {
                                if (item.IdEtapaComparador != -1)
                                    grdList.SetValue("EtapaComparador", item.IdEtapaComparador);

                                continue;
                            }
                        }

                        if (nameChild == "cboConditionalIF")
                        {
                            UIComboBox inputCombo = (UIComboBox)childControls;
                            var inputValue = (decimal)(inputCombo.SelectedIndex == -1 ? -1 : Convert.ToDecimal(inputCombo.SelectedValue));
                            item.IdCondicional = Convert.ToInt32(inputValue);

                            if (item.IsUpdate)
                            {
                                if (item.IdCondicional != -1)
                                    grdList.SetValue("Condicional", item.IdCondicional);

                                continue;
                            }
                        }

                        if (nameChild == "cboConditionalTrue")
                        {
                            UIComboBox inputCombo = (UIComboBox)childControls;
                            var inputValue = (decimal)(inputCombo.SelectedIndex == -1 ? -1 : Convert.ToDecimal(inputCombo.SelectedValue));
                            item.ComparacaoVerdadeira = Convert.ToInt32(inputValue);

                            if (item.IsUpdate)
                            {
                                if (item.ComparacaoVerdadeira != -1)
                                    grdList.SetValue("ComparacaoVerdadeira", item.ComparacaoVerdadeira);

                                continue;
                            }
                        }

                        if (nameChild == "cboConditionalFalse")
                        {
                            UIComboBox inputCombo = (UIComboBox)childControls;
                            var inputValue = (decimal)(inputCombo.SelectedIndex == -1 ? -1 : Convert.ToDecimal(inputCombo.SelectedValue));
                            item.ComparacaoFalsa = Convert.ToInt32(inputValue);

                            if (item.IsUpdate)
                            {
                                if (item.ComparacaoFalsa != -1)
                                    grdList.SetValue("ComparacaoFalsa", item.ComparacaoFalsa);

                                continue;
                            }
                        }

                    }
                }

            }

            //GridEXSortKey sortKey;
            //GridEXColumn column;
            //grdList.RootTable.SortKeys.Clear();
            //column = grdList.RootTable.Columns["Order"];
            //sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            //grdList.RootTable.SortKeys.Add(sortKey);
            //grdList.Refetch();
            //panelSettingStep.Controls.Clear();
            //ResizePanelExecution();

            FormatGrid();

        }

        private void SaveStepSettingsCommandControl(int rowIndex, Control usrControl)
        {
            decimal ordemNova = 0;
            decimal ordemAtual = 0;
            grdList.GetRow(rowIndex);
            var item = gridPlanoTeste.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtNome")
                {
                    item.StepName = inputControls.Text;
                    grdList.SetValue("StepName", item.StepName);
                }

                if (name == "txtVariavel")
                {
                    item.Variavel = inputControls.Text;
                    grdList.SetValue("Variavel", item.Variavel);
                }

               
                if (name == "txtDescription")
                {
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtOrdem")
                {
                    
                    if(inputControls.Tag != null)
                    {
                        ordemNova = Convert.ToDecimal(inputControls.Text);
                        ordemAtual = Convert.ToDecimal(inputControls.Tag);
                    }
                    else
                    {
                        item.Order = Convert.ToDecimal(inputControls.Text);
                        grdList.SetValue("Order", item.Order.ToString());
                    }
                        
                }

                if (name == "txtDelay")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Delay = (decimal)inputTxt.Value;
                    grdList.SetValue("Delay", item.Delay.ToString());
                }


                if (name == "cboConditionalParent")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                    item.OrderParent = orderParent;
                    
                    

                    //if (item.IsUpdate)
                    //{
                    //    if (item.OrderParent != -1)
                    //        grdList.SetValue("OrderParent", item.OrderParent);

                    //    //continue;
                    //}

                    //if (item.OrderParent != -1)
                    //{
                    //    var listOrderParent = new List<decimal>();
                    //    foreach (GridEXRow row in grdList.GetDataRows())
                    //    {
                    //        if ((decimal)row.Cells["Order"].Value == item.Order)
                    //            continue;

                    //        if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                    //            listOrderParent.Add((decimal)row.Cells["Order"].Value);
                    //    }

                    //    decimal childOrder = (decimal)(listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max());
                    //    childOrder += (decimal)0.1;

                    //    grdList.SetValue("OrderParent", item.OrderParent);
                    //    grdList.SetValue("Order", childOrder);
                    //    item.Order = childOrder;
                    //    item.IsUpdate = true;

                    //}

                }
            }


            //if(ordemNova > 0)
            //{
            //    var data = modFunction.ReordenarLinha(gridPlanoTeste, (int)ordemAtual, (int)ordemNova);
            //    grdList.DataSource = data;
            //    grdList.ColumnAutoResize = true;
            //    grdList.AllowEdit = InheritableBoolean.False;
            //    grdList.RetrieveStructure();
            //    grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
            //    modFunction.FormatGridTestPlanExecution(grdList);
            //}

            //GridEXSortKey sortKey;
            //GridEXColumn column;
            //grdList.RootTable.SortKeys.Clear();
            //column = grdList.RootTable.Columns["Order"];
            //sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            //grdList.RootTable.SortKeys.Add(sortKey);
            //grdList.Refetch();
            //panelSettingStep.Controls.Clear();
            //ResizePanelExecution();

            FormatGrid();

        }

        private void ResizePanelExecution()
        {
            var parent = this.ParentForm;
            if (parent == null || parent.GetType() != typeof(frmMain))
                return;

            var widthPanelDiference = parent.Width - panelMain.Width;
            panelTestPlanExecution.Size = new Size(widthPanelDiference - 35, panelTestPlanExecution.Height);
            grdList.ColumnAutoResize = true;
            grdList.Update();
            grdList.Refresh();
            return;
        }

        private void AddSimpleStep(System.Windows.Forms.TreeNode node, string type)
        {
            var inputGrid = new TestPlanAddStepGridModel
            {
                Image = "",
                Name = node.Text.TrimEnd(),
                StepName = node.Text.TrimEnd(),
                Order = grdList.RowCount + 1,
                Type = type,
                Description = $"{node.Parent.Text.TrimEnd()}\\{node.Text.TrimEnd()}",
                Delay = (type == "Delay" ? 1 : 0),
                Status = "aguardando",
                Result = "",
                Duration = "00:00:00",
                IdInstrument = new Guid(node.Name),
            };

            //if (type != "Delay" && type != "Command")
            //    GetConditionalDescription(input, inputGrid);

            gridPlanoTeste.Add(inputGrid);
            dataGrid.Add(inputGrid);

            //grdList.DataSource = dataGrid;
            //grdList.ColumnAutoResize = true;
            //grdList.AllowEdit = InheritableBoolean.False;
            //grdList.RetrieveStructure();
            //grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
            //modFunction.FormatGridTestPlanExecution(grdList);
            FormatGrid();
        }

        private void trvMain_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            lblNome.Text = "Nome";
            planoTesteBuilder = new TestPlanBuilder();
            gridPlanoTeste = new List<TestPlanAddStepGridModel>();
            dataGrid = new List<TestPlanAddStepGridModel>();

            grdList.DataSource = dataGrid;
            grdList.ColumnAutoResize = true;
            grdList.AllowEdit = InheritableBoolean.False;
            grdList.RetrieveStructure();
            grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
            modFunction.FormatGridTestPlanExecution(grdList, gridPlanoTeste);
        }

        private void lblNome_DoubleClick(object sender, EventArgs e)
        {
            txtNome.Text = lblNome.Text;
            txtNome.Visible = true;
            lblNome.Text = "    ";
            lblNome.Visible = false;
            txtNome.Focus();

            if(lblNome.Text.Trim() != "" && lblNome.Text.Trim() != "Nome")
            {
                btnHistorico.Visible = true;
                btnVisualizar.Visible = true;
            }
            else
            {
                btnHistorico.Visible = false;
                btnVisualizar.Visible = false;
            }
        }

        private void txtNome_Leave(object sender, EventArgs e)
        {
            txtNome.Visible = false;
            lblNome.Visible = true;
            lblNome.Text = txtNome.Text;
        }

        private void btnCarregar_Click(object sender, EventArgs e)
        {
           

            var diretorio = $"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Files\\PlanosTeste";
            
            // Garante que o diretório exista
            if (!Directory.Exists(diretorio))
                Directory.CreateDirectory(diretorio);

            // Cria o diálogo de seleção de arquivos
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = diretorio;
                openFileDialog.Filter = "Planos de Teste OpenTap (*.TapPlan)|*.TapPlan";
                openFileDialog.Title = "Selecione um Plano de Teste";
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string arquivoSelecionado = openFileDialog.FileName;
                    string nomePlanoTeste = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                    lblNome.Text = nomePlanoTeste;

                    try
                    {
                        planoTesteBuilder = new TestPlanBuilder();
                        // Carrega o plano de teste
                        var testPlan = TapPlanLoader.Load(arquivoSelecionado);

                        if(testPlan != null && testPlan.Steps.Any())
                        {
                            gridPlanoTeste = new List<TestPlanAddStepGridModel>();
                            dataGrid = new List<TestPlanAddStepGridModel>();

                            foreach (var item in testPlan.Steps)
                            {
                                decimal? stepComparador = null;
                                if (item.EtapaComparada != null)
                                {
                                    var step = testPlan.Steps.FirstOrDefault(x => x.StepOrder == item.OrdemEtapaComparada);

                                    if(step != null)
                                        stepComparador = step.StepOrder;
                                }

                                var inputGrid = new TestPlanAddStepGridModel
                                {
                                    Image = "",
                                    Name = item.Name.Value,
                                    Order = (decimal)item.StepOrder,
                                    StepName = item.StepName,
                                    Type = GetStepType(item.Type),
                                    Description = GetStepDescription(item),
                                    Delay = (decimal)(item.DelaySecs != null ? item.DelaySecs :(GetStepType(item.Type) != "Delay" ? 0 : 1)),
                                    Status = "aguardando",
                                    Result = "",
                                    Variavel = item.Variavel,
                                    Duration = "00:00:00",
                                    IdInstrument = (item.Instrument == null ? null : item.Instrument.Id),
                                    TestStepId = item.Id,
                                    IdCondicional = (int?)item.Operacao,
                                    IdEtapaComparador = stepComparador,
                                    ResultadoEsperado = item.ValorEsperado,
                                    ComparacaoVerdadeira = item.ComparacaoVerdadeira,
                                    ComparacaoFalsa = item.ComparacaoFalsa,
                                    Count = item.Count,
                                    OrderParent = Convert.ToDecimal(item.OrderParent != null ? item.OrderParent.Value : null),
                                    LocalScript = item.LocalScript,
                                    ArgumentosScript = item.ArgumentosScript,
                                    Executavel = item.Executavel
                                };

                                gridPlanoTeste.Add(inputGrid);
                                dataGrid.Add(inputGrid);

                                //Verifica se existe etapas filhas
                                BuildChidrenSteps(item, stepComparador, false);

                            }

                            //grdList.DataSource = dataGrid;
                            //grdList.ColumnAutoResize = true;
                            //grdList.AllowEdit = InheritableBoolean.False;
                            //grdList.RetrieveStructure();
                            //grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
                            //modFunction.FormatGridTestPlanExecution(grdList);
                            FormatGrid();

                            btnHistorico.Visible = true;
                            btnVisualizar.Visible = true;

                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao carregar plano: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        btnHistorico.Visible = false;
                        btnVisualizar.Visible = false;
                    }
                }
            }
        }

        private void BuildChidrenSteps(Service.PlanoTeste.TestStep item, decimal? stepComparador, bool neto = false)
        {
            var valorIncremental = (neto == true ? 0.01m : 0.1m);

            foreach (var child in item.ChildTestSteps)
            {
                var inputGridChild = new TestPlanAddStepGridModel
                {
                    Image = "",
                    Name = child.Name.Value,
                    Order = (decimal)child.StepOrder,
                    StepName = child.StepName,
                    Type = GetStepType(child.Type),
                    Description = GetStepDescription(child),
                    Delay = (decimal)(child.DelaySecs != null ? child.DelaySecs : (GetStepType(child.Type) != "Delay" ? 0 : 1)),
                    Status = "aguardando",
                    Result = "",
                    Variavel = child.Variavel,
                    Duration = "00:00:00",
                    IdInstrument = (child.Instrument == null ? null : child.Instrument.Id),
                    TestStepId = child.Id,
                    OrderParent = (decimal?)item.StepOrder,
                    IdCondicional = (int?)child.Operacao,
                    IdEtapaComparador = stepComparador,
                    ResultadoEsperado = child.ValorEsperado,
                    ComparacaoVerdadeira = child.ComparacaoVerdadeira,
                    ComparacaoFalsa = child.ComparacaoFalsa,
                    LocalScript = child.LocalScript,
                    ArgumentosScript = child.ArgumentosScript,
                    Count = child.Count,
                    Executavel = child.Executavel
                };

                gridPlanoTeste.Add(inputGridChild);
                dataGrid.Add(inputGridChild);

                //Atualiza Ordem dos Filhos
                if (inputGridChild.OrderParent != null && inputGridChild.OrderParent > 0)
                {
                    var valueOrderParent = gridPlanoTeste.Where(x => x.Order == inputGridChild.OrderParent).FirstOrDefault();
                    var listChildren = gridPlanoTeste.Where(x => x.OrderParent == inputGridChild.OrderParent).ToList();

                    foreach (var rowFilha in listChildren.Select((valor, indice) => new { valor, indice }))
                    {
                        if (rowFilha.valor.OrderParent != null && rowFilha.valor.OrderParent > 0 && rowFilha.valor.Order == inputGridChild.Order)
                        {
                            rowFilha.valor.Order = (decimal)rowFilha.valor.OrderParent + (valorIncremental * (rowFilha.indice + 1));
                        }
                    }
                }

                //Verifica se existe netos
                BuildChidrenSteps(child, null, true);

            }
        }

        private string GetStepDescription(Service.PlanoTeste.TestStep testStep)
        {
            var tipo = GetStepType(testStep.Type);


            switch (tipo)
            {
                case "Instrumento":
                    return $"{testStep.Instrument.Name}\\{testStep.StepName}";
                default:
                    return $"Básicos\\{tipo}"; ;
            }
        }

        private string GetStepType(string tipo)
        {
            switch (tipo)
            {
                case "ManagementTestSystem.Service.PlanoTeste.DynamicScriptPythonTestStep":
                    return "Python";
                case "ManagementTestSystem.Service.PlanoTeste.DelayStepCustom":
                    return "Delay";
                case "ManagementTestSystem.Service.PlanoTeste.RepeatStepCustom":
                    return "Loop";
                case "ManagementTestSystem.Service.PlanoTeste.RepeatStepLoop":
                    return "Loop";
                case "ManagementTestSystem.Service.PlanoTeste.ParallelStepCustom":
                    return "Paralelo";
                case "ManagementTestSystem.Service.PlanoTeste.TestStepIFCustom":
                    return "IF";
                case "ManagementTestSystem.Service.PlanoTeste.DynamicTestStep":
                    return "Instrumento";
                case "ManagementTestSystem.Service.PlanoTeste.DynamicCanFDTestStep":
                    return "Instrumento";

                default:
                    return "N/A";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Verifica se já possui nome
            if (lblNome.Text == "" || lblNome.Text == "Nome")
            {
                MessageBox.Show("Insira um nome válido para o plano de teste antes de iniciar!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblNome.Focus();
                return;
            }

            if (!gridPlanoTeste.Any())
            {
                MessageBox.Show("Não existem etapas para serem executadas", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                SavePlanoTeste(false);
                MessageBox.Show("Dados salvo com sucesso!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível salvar os dados", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Log($"Erro ao salvar plano de teste: {ex.Message}");
                throw;
            }
           
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
           

            if (visualizacaoIsOpen)
                return;

            visualizacaoIsOpen = true;

            var variavelList = gridPlanoTeste.Select(x => x.Variavel).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var oForm = new frmHistorico();
            oForm.PlanoTesteName = lblNome.Text.Trim();
            // REGISTRA o evento ANTES de abrir
            oForm.FormClosed += (s, args) =>
            {
                visualizacaoIsOpen = false;
                return;
            };
            oForm.Show();

        }

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            if (chartIsOpen)
                return;

            chartIsOpen = true;

            var variavelList = gridPlanoTeste.Select(x => x.Variavel).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var oForm = new frmVisualizacao();
            oForm.ListaVariaveis = variavelList;
            // REGISTRA o evento ANTES de abrir
            oForm.FormClosed += (s, args) =>
            {
                chartIsOpen = false;
                return;
            };
            oForm.Show();
        }

        private void FormatGrid()
        {
            var dataSet = modFunction.CriarDataSetHierarquicoDinamico(gridPlanoTeste);
            grdList.DataSource = dataSet;
            grdList.DataMember = "TableMain";
            grdList.RetrieveStructure(true);
            grdList.Hierarchical = true;
            grdList.AllowChildTableGroups = true;
            grdList.EmptyRows = false;
            grdList.RootTable.HierarchicalMode = HierarchicalMode.UseChildTables;
            grdList.RootTable.PreviewRow = false;
            grdList.RootTable.ChildTables[0].PreviewRow = false;

            modFunction.FormatGridTestPlanExecution(grdList, gridPlanoTeste);

            foreach (GridEXTable table in grdList.Tables)
            {
                table.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.False;
            }
            grdList.EmptyRows = false;
            grdList.RootTable.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.False;

            grdList.Refresh();

            GridEXSortKey sortKey;
            GridEXColumn column;
            grdList.RootTable.SortKeys.Clear();
            column = grdList.RootTable.Columns["Order"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            grdList.RootTable.SortKeys.Add(sortKey);
            grdList.Refetch();
            grdList.ExpandRecords();
            panelSettingStep.Controls.Clear();
            ResizePanelExecution();
        }
    }

    [Display("File Result Listener", Group: "Loggers", Description: "Salva os logs e resultados das etapas em um arquivo .txt")]
    public class FileResultListener : ResultListener
    {
        private System.Windows.Forms.TextBox _textBox;
        private StreamWriter _writer;
        private string _filePath;
        private DateTime _startTime;
        private readonly SynchronizationContext _syncContext;

        public FileResultListener(System.Windows.Forms.TextBox textBox)
        {
            // Define o caminho padrão
            string folder = Path.Combine(Environment.CurrentDirectory, "TestLogs");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, $"TestLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            _textBox = textBox;
            _syncContext = SynchronizationContext.Current;
        }

        private void Log(string message)
        {
            var fullMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";

            _writer.WriteLine(fullMessage);
            _writer.Flush();

            if (_textBox != null && !_textBox.IsDisposed)
            {
                //if (_textBox.InvokeRequired)
                //{
                //    _textBox.Invoke(new Action(() => _textBox.AppendText(message + Environment.NewLine)));
                //}
                //else
                //{
                //    _textBox.AppendText(message + Environment.NewLine);
                //}

               // _textBox.AppendText(message + Environment.NewLine);

                _syncContext.Post(_ => _textBox.AppendText(fullMessage + Environment.NewLine), null);
            }
        }

        public override void OnTestPlanRunStart(TestPlanRun planRun)
        {


            _startTime = DateTime.Now;
            _writer = new StreamWriter(_filePath, append: false, Encoding.UTF8);
            _writer.WriteLine($"===== INÍCIO DO PLANO DE TESTE =====");
            _writer.WriteLine($"Plano: {planRun.TestPlanName}");
            _writer.WriteLine($"Início: {_startTime:yyyy-MM-dd HH:mm:ss}");
            _writer.WriteLine();
            _writer.Flush();

            Log("▶ Plano de teste iniciado.");
        }

        public override void OnTestStepRunStart(TestStepRun stepRun)
        {
            _writer.WriteLine($"[START] Etapa: {stepRun.TestStepName} - {DateTime.Now:HH:mm:ss}");
            _writer.Flush();
        }

        public override void OnTestStepRunCompleted(TestStepRun stepRun)
        {

            _writer.WriteLine($"[END]   Etapa: {stepRun.TestStepName} - Resultado: {stepRun.Verdict} - {DateTime.Now:HH:mm:ss}");
            _writer.WriteLine();
            _writer.Flush();
        }

        public override void OnTestPlanRunCompleted(TestPlanRun planRun, Stream logStream)
        {
            var endTime = DateTime.Now;
            _writer.WriteLine("===== FIM DO PLANO DE TESTE =====");
            _writer.WriteLine($"Término: {endTime:yyyy-MM-dd HH:mm:ss}");
            _writer.WriteLine($"Resultado Final: {planRun.Verdict}");
            _writer.WriteLine($"Duração total: {(endTime - _startTime).TotalSeconds:F2} segundos");
            _writer.Flush();
            _writer.Close();
        }
    }
}
