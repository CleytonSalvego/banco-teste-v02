using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using ManagementTestSystem.App.Pages.Dut;
using ManagementTestSystem.App.Pages.Instrument;
using ManagementTestSystem.App.Pages.TestPlan.AddDut;
using ManagementTestSystem.App.Pages.TestPlan.AddInstrument;
using ManagementTestSystem.App.Pages.TestPlan.Execution;
using ManagementTestSystem.App.Pages.TestPlan.Settings;
using ManagementTestSystem.App.Pages.TestPlan.Steps;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using ManagementTestSystem.NationalInstruments.Visa.Adapter;
using ManagementTestSystem.Service.PlanoTeste;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ScrollBars = Janus.Windows.GridEX.ScrollBars;

namespace ManagementTestSystem.App.Pages.TestPlan
{

    public partial class usrTestPlan : UserControl
    {
        TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
        private readonly IDutService _dutService;
        private readonly IInstrumentService _instrumentService;
        private readonly IInterfaceService _interfaceService;
        private readonly IVisaManager _visaManager;

        Stopwatch stopwatchTotal = new Stopwatch();
        Stopwatch stopwatchGrid = new Stopwatch();
        Stopwatch[] stopwatchGridThread = new Stopwatch[0];
        Stopwatch[] stopwatchChildGridThread = new Stopwatch[0];
        
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer timerThread = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer timerChildrenThread = new System.Windows.Forms.Timer();
        
        TimeSpan timeSpanTotal = new TimeSpan();

        Thread[] Threads = new Thread[0];
        Thread[] ThreadsChildren = new Thread[0];

        bool stopExecution = false;
        GridEXRow currentRow = null;
        GridEXRow currentChildrenRow = null;
        int progressValueIncrement = 0;

        public TestPlanBase testPlan = new TestPlanBase();
        
        public ImageList imageList = new ImageList();
        List<TestPlanAddStepGridModel> dataGrid = new List<TestPlanAddStepGridModel>();

        public bool executingPlan = false;
        public bool executingPlanChildren = false;

        public List<decimal> executingStepsChildren = new List<decimal>();

        public int imageLoading = 1;

        public bool closeThreads = false;


        public usrTestPlan(IDutService dutService,
                           IInstrumentService instrumentService,
                           IInterfaceService interfaceService,
                           IVisaManager visaManager)
        {
            InitializeComponent();
            _dutService = dutService;
            _instrumentService = instrumentService;
            _interfaceService = interfaceService;
            _visaManager = visaManager;
        }

        private void usrTestPlan_Load(object sender, EventArgs e)
        {
            ConfigureUserControl();

            //Normal Timer
            timer.Tick += new EventHandler(timer_tick);
            timer.Interval = 100; //100 ms = 10 seconds
            timer.Enabled = true;
            ////Thread Timer
            //timerThread.Tick += new EventHandler(timerThread_tick);
            //timerThread.Interval = 100; //100 ms = 10 seconds
            //timerThread.Enabled = true;

            ////Thread Timer - Children
            //timerChildrenThread.Tick += new EventHandler(timerChildrenThread_tick);
            //timerChildrenThread.Interval = 100; //100 ms = 10 seconds
            //timerChildrenThread.Enabled = true;

            timeSpanTotal = TimeSpan.Zero;
            stopwatchTotal.Reset();

            foreach (Stopwatch stopWatch in stopwatchGridThread)
            {
                if(stopWatch != null) stopWatch.Reset();
            }

            foreach (Stopwatch stopWatch in stopwatchChildGridThread)
            {
                if (stopWatch != null) stopWatch.Reset();
            }


            progressBarDuration.BackgroundFormatStyle.BackColor = Color.WhiteSmoke;
            progressBarDuration.ProgressFormatStyle.BackColor = Color.DarkGreen;
            testPlan.Duts = new List<DutBase>();
            testPlan.Instruments = new List<InstrumentModel>();
            executingStepsChildren = new List<decimal>();
            LoadTreeViewMainBlank();
            hidePanelSettingsStep();
        }

        private void ConfigureUserControl()
        {
            progressBarDuration.Minimum = 0;
            progressBarDuration.Maximum = 0;
            progressBarDuration.ResetText();
            lblDurationTotal.Text = "00:00:00";

            txtTestPlanDescription.Text = "";
            txtTestPlanName.Text = "";
            txtTestPlanDescription.Visible = false;
            txtTestPlanName.Visible = false;

            lblTestPlanName.Text = "Duplo click para renomear";
            lblTestPlanDescription.Text = "Duplo click para informar uma descrição";
            testPlan = new TestPlanBase();
            trvMain.Nodes.Clear();

            grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;

        }

        public void timer_tick(object source, EventArgs e)
        {
            imageLoading = imageLoading >= 5 ? 1 : ++imageLoading;
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\loading{imageLoading.ToString()}.png");
            if (!stopwatchTotal.IsRunning) return;
            if (stopExecution == true) return;

            var time = stopwatchTotal.Elapsed;
            lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);

            if (progressBarDuration.Value >= progressBarDuration.Maximum) 
                progressBarDuration.Value = 0;
                
            progressBarDuration.Value += 5;

            var timeStep = stopwatchGrid.Elapsed;
            currentRow.Cells["Image"].Image = image;
            currentRow.Cells["Duration"].Text = String.Format("{0:00}:{1:00}:{2:00}", timeStep.Hours, timeStep.Minutes, timeStep.Seconds);

        }

        public void timerThread_tick(object source, EventArgs e)
        {
            imageLoading = imageLoading >= 5 ? 1 : ++imageLoading;
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\loading{imageLoading.ToString()}.png");
            var imageCheck = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\check.png");
            //if (!stopwatchTotal.IsRunning) return;
            if (!executingPlan) return;
            var time = stopwatchTotal.Elapsed;
            lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);

            if (progressBarDuration.Value >= progressBarDuration.Maximum)
                progressBarDuration.Value = 0;

            progressBarDuration.Value += 5;

            var index = 0;
            foreach (var item in testPlan.TestPlanSteps.OrderBy(x => x.Order))
            {
                if (stopwatchGridThread[index] == null)
                {
                    stopwatchGridThread[index] = new Stopwatch();
                    stopwatchGridThread[index].Start();
                    continue;
                }

                var timeStep = stopwatchGridThread[index].Elapsed;
                //grdList.GetRow(index);
                GridEXRow gridRow = grdList.GetRow(index);
                grdList.Row = gridRow.RowIndex;

                if (!stopwatchGridThread[index].IsRunning)
                {
                    var thread = getRunningThread(item.Order.ToString());

                    if (thread != null && thread.ThreadState == System.Threading.ThreadState.Running)
                        grdList.CurrentRow.Cells["Image"].Image = imageCheck;

                    grdList.CurrentRow.Cells["Duration"].Text = String.Format("{0:00}:{1:00}:{2:00}", timeStep.Hours, timeStep.Minutes, timeStep.Seconds);
                }
                else
                {
                    grdList.CurrentRow.Cells["Image"].Image = image;
                    grdList.CurrentRow.Cells["Duration"].Text = String.Format("{0:00}:{1:00}:{2:00}", timeStep.Hours, timeStep.Minutes, timeStep.Seconds);
                }
                    
                index++;
            }



            var threadRunning = -1;
            foreach (Thread thread in Threads)
            {
                if (thread != null && thread.IsAlive == true)
                    threadRunning++;
            }

            if (threadRunning == -1)
            {
                stopwatchTotal.Stop();
                executingPlan = false;
                executingPlanChildren = false;
                var timeTotal = stopwatchTotal.Elapsed;
                lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", timeTotal.Hours, timeTotal.Minutes, timeTotal.Seconds);
                progressBarDuration.Value = 100;

                Threads = new Thread[0];
            }


        }

        public void timerChildrenThread_tick(object source, EventArgs e)
        {
            imageLoading = imageLoading >= 5 ? 1 : ++imageLoading;
            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\loading{imageLoading.ToString()}.png");
            var imageCheck = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\check.png");

            //Console.WriteLine($"Excuting Plan Children - {executingPlanChildren}");

            if (!executingPlanChildren) return;

            //Console.WriteLine($"Excuting Steps Children - {executingStepsChildren.Any()}");

            if (!executingStepsChildren.Any()) return;

            var index = 0;

            for (int i = 0; i < executingStepsChildren.Count; i++)
            {
                if (stopwatchChildGridThread[index] == null)
                {
                    stopwatchChildGridThread[index] = new Stopwatch();
                    stopwatchChildGridThread[index].Start();
                    continue;
                }

                var timeStep = stopwatchChildGridThread[index].Elapsed;

                GridEXRow gridRow = null;

                //foreach (GridEXRow row in grdList.GetDataRows())
                //{
                //    if (executingStepsChildren.Count() < (i +1)) continue; 
                //    if ((decimal)row.Cells["Order"].Value != (decimal)executingStepsChildren[i]) continue;

                //    //GridEXRow gridRow = grdList.GetRow(row.RowIndex);
                //    GridEXRow gridRow = grdList.GetRow(row.AbsolutePosition - 1);
                //    grdList.Row = gridRow.RowIndex;
                //}

                foreach (GridEXRow row in grdList.GetDataRows())
                {
                    if ((decimal)row.Cells["Order"].Value != (decimal)executingStepsChildren[i]) continue;
                    //gridRow = grdList.GetRow(row.RowIndex);
                    gridRow = grdList.GetRow(row.AbsolutePosition - 1);
                }

                //Console.WriteLine($"Children Order: {grdList.CurrentRow.Cells["Order"].Value.ToString()} -  watchChild: {stopwatchChildGridThread[index].IsRunning}");


                if (!stopwatchChildGridThread[index].IsRunning)
                {
                    var thread = getRunningChildrenThread(executingStepsChildren[i].ToString());

                    if (thread != null && (thread.ThreadState == System.Threading.ThreadState.Running || thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin))
                        gridRow.Cells["Image"].Image = imageCheck;

                    gridRow.Cells["Duration"].Text = String.Format("{0:00}:{1:00}:{2:00}", timeStep.Hours, timeStep.Minutes, timeStep.Seconds);

                    Console.WriteLine($"Children - Index:{gridRow.RowIndex} - Linha: {gridRow.AbsolutePosition} -  Order: {gridRow.Cells["Order"].Value.ToString()} -  Parado - ListChild: {executingStepsChildren.Count().ToString()} - watch: {stopwatchChildGridThread[index].IsRunning}");
                }
                else
                {
                    gridRow.Cells["Image"].Image = image;
                    gridRow.Cells["Duration"].Text = String.Format("{0:00}:{1:00}:{2:00}", timeStep.Hours, timeStep.Minutes, timeStep.Seconds);
                    Console.WriteLine($"Children - Index:{gridRow.RowIndex} - Linha: {gridRow.AbsolutePosition} -  Order: {gridRow.Cells["Order"].Value.ToString()} -  Rodando - ListChild: {executingStepsChildren.Count().ToString()} - watch: {stopwatchChildGridThread[index].IsRunning}");
                }

                index++;
            }

           // Console.WriteLine($"ThreadChildren: {ThreadsChildren.Count()}");

            var threadRunning = -1;
            foreach (Thread thread in ThreadsChildren)
            {
                if (thread != null && thread.IsAlive == true)
                    threadRunning++;
            }

            if (threadRunning == -1)
            {
                foreach (Thread thread in Threads)
                {
                    if (thread != null && thread.IsAlive == true)
                        threadRunning++;
                }
            }

            if (threadRunning == -1)
            {
                Console.WriteLine($"Apagando Threads");

                executingPlanChildren = false;
                //ThreadsChildren = new Thread[0];
                timerChildrenThread.Dispose();
            }


        }

        private void ResetGridExecution()
        {
            //stopwatchGrid.Reset();
            foreach (Stopwatch stopWatch in stopwatchGridThread)
            {
                if (stopWatch !=null) stopWatch.Reset();
            }
                
            progressBarDuration.Value = 0;
            lblDurationTotal.Text = "00:00:00";

            var image = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\inactive_circle.png");

            foreach (GridEXRow row in grdList.GetDataRows())
            {
                row.Cells["Image"].Image = image;
                row.Cells["Result"].Text = "Pass/Fail";
                row.Cells["Result"].FormatStyle = new GridEXFormatStyle() { FontBold = TriState.False, ForeColor = Color.Black };
                row.Cells["Duration"].Text = "00:00:00";
            }
        }

        private void LoadTreeViewMainBlank()
        {
            LoadImagesTreeView();

            trvMain.Nodes.Clear();
            trvMain.ImageList = imageList;
            trvMain.CheckBoxes = false;
            trvMain.Enabled = true;

            TreeNode rootInstrument = trvMain.Nodes.Add("Instrumentos");
            ColorNode(rootInstrument, Color.DimGray, Color.DimGray, false, true);
            rootInstrument.ImageIndex = 1;
            rootInstrument.SelectedImageIndex = 1;

            TreeNode rootBasicFlow = trvMain.Nodes.Add("Básicos");
            ColorNode(rootBasicFlow, Color.DimGray, Color.DimGray, false, true);
            rootBasicFlow.ImageIndex = 0;
            rootBasicFlow.SelectedImageIndex = 0;

            var enumValues = Enum.GetValues(typeof(BasicFlowEnum)).Cast<BasicFlowEnum>().Select(x => new { Value = (int)x, Name = x.ToString() });

            foreach (var item in enumValues)
            {
                rootBasicFlow.Nodes.Add(item.Value.ToString(), item.Name);
            }

            //trvMain.ExpandAll();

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
            if (e.Node.Parent == null && e.Node.Text == "Instrumentos")
            {
                var form = new frmAddInstrument(_instrumentService, _visaManager);
                form.testPlanInstrumentList = testPlan.Instruments;
                form.ShowDialog();
                var itemList = form.itemSelectedList;
                var nodeInstrument = modFunction.GetNodeByText(trvMain.Nodes, "Instrumentos");

                foreach (var item in itemList)
                {
                    TreeNode rootInstrumentCommand = nodeInstrument.Nodes.Add(item.Id.ToString(), $"{item.Identifier} - {item.Name}");
                    testPlan.Instruments.Add(new InstrumentModel { Instrument = item, InstrumentCommands = LoadInsturmentCommands(item.Id)});
                    foreach (var instrument in itemList)
                    {
                        var instruments = testPlan.Instruments.Where(x => x.Instrument.Identifier == instrument.Identifier).FirstOrDefault();
                        
                        if (instruments != null && instruments.Instrument != null)
                        {
                            foreach (var command in instruments.InstrumentCommands)
                            {
                                if (command != null)
                                    rootInstrumentCommand.Nodes.Add(command.Id.ToString(), $"{command.Description}");
                            }
                        }
                    }

                }
                trvMain.ExpandAll();

                return;
            }
            
            if (e.Node.Parent != null && e.Node.Parent.Parent != null && e.Node.Parent.Parent.Text == "Instrumentos")
            {
                AddCommandStep(e.Node);
                trvMain.ExpandAll();
                return;
            }

            if (e.Node.Parent != null && e.Node.Text == "Instrumentos")
            {
                AddCommandStep(e.Node);
                trvMain.ExpandAll();
                return;
            }

            if (e.Node.Parent != null && e.Node.Parent.Text == "Instrumentos")
            {
                var instrument = testPlan.Instruments.Where(x => x.Instrument.Id == new Guid(e.Node.Name)).FirstOrDefault();
                var frm = new frmInstrumentUpdate(_instrumentService);
                frm.instrumentModel = instrument;
                frm.ShowDialog();

                var node = modFunction.GetNodeByName(trvMain.Nodes, e.Node.Name);
                node.Text = textInfo.ToTitleCase($"{instrument.Instrument.Name.ToLower()} - {instrument.Instrument.Identifier.ToLower()}");

            }

            if (e.Node.Parent != null && e.Node.Parent.Text == "Básicos")
            {
                switch (e.Node.Text)
                {

                    case "Dialog":
                        // ShowDialogAddStep(e);
                        DialogAddStep(e);
                        trvMain.ExpandAll();
                        break;

                    case "IF":
                        //ShowIFAddStep(e);
                        IFAddStep(e);
                        trvMain.ExpandAll();
                        break;

                    case "Delay":
                        //ShowDelayAddStep(e);
                        DelayAddStep(e);
                        trvMain.ExpandAll();
                        break;

                    case "Command":
                        //ShowDelayAddStep(e);
                        CommandAddStep(e);
                        trvMain.ExpandAll();
                        break;


                    default:
                        Console.WriteLine("Nothing");
                        trvMain.ExpandAll();
                        break;
                }
            }


            //trvMain.Refresh();  
           trvMain.ExpandAll();    

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var parent = this.ParentForm;
            if (parent == null || parent.GetType() != typeof(frmMain))
                return;

            Panel panelContainer = (parent as frmMain).Controls["panelContainer"] as Panel;

            modFunction.RemoveControl(panelContainer, this);
        }

        private Dictionary<string, string> GetConditionalResponse(TestPlanAddStepModel input)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();

            //if (input.DialogResponse == ConditionalTestPlanResponseEnum.NA) 
            //{
            //    result.Add("OK", "OK");
            //    result.Add("NOK", "");
            //}
            if (input.DialogResponse == null || input.DialogResponse == ConditionalTestPlanResponseEnum.YESNO)
            {
                result.Add("OK", "YES");
                result.Add("NOK", "NO");
            }
            if (input.DialogResponse == ConditionalTestPlanResponseEnum.OKCANCEL)
            {
                result.Add("OK", "OK");
                result.Add("NOK", "CANCEL");
            }


            return result;
        }

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Itens Plan Test");
            foreach (var item in testPlan.TestPlanSteps.OrderBy(x => x.Order))
            {
                Console.WriteLine($"Order: {item.Order} - {item.Description} - Possui Parent: {item.OrderParent}");
            }

            Console.WriteLine("Itens Grid");
            foreach (GridEXRow row in grdList.GetDataRows())
            {
                Console.WriteLine($"Index: {row.RowIndex} - Linha: {row.AbsolutePosition} - Order: {row.Cells["Order"].Value} - Possui Parent: {row.Cells["OrderParent"].Value}");
            }

            ExecuteDefault();
            //ExecuteThread();

        }

        private async void ExecuteDefault()
        {
            executingStepsChildren.Clear();

            var totalRow = grdList.RowCount;
            progressValueIncrement = 100 / totalRow;

            var index = 0;
            ResetGridExecution();
            currentRow = null;

            timeSpanTotal = TimeSpan.Zero;
            stopwatchTotal.Reset();
            stopwatchTotal.Start();

            progressBarDuration.Minimum = 0;
            progressBarDuration.Maximum = 100;
            progressBarDuration.ShowPercentage = false;

            foreach (var item in testPlan.TestPlanSteps.OrderBy(x => x.Order))
            {
                if (stopExecution == true)
                {
                    stopwatchTotal.Stop();
                    stopwatchGrid.Stop();
                    lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", timeSpanTotal.Hours, timeSpanTotal.Minutes, timeSpanTotal.Seconds);
                    stopExecution = false;
                    return;
                };

                if (item.OrderParent == -1)
                {
                    await ExecuteStep(item, index);
                }

                index++;
            }

            stopwatchTotal.Stop();
            lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", timeSpanTotal.Hours, timeSpanTotal.Minutes, timeSpanTotal.Seconds);
            progressBarDuration.Value = 100;
        }

        private async void ExecuteChildrenThread(decimal orderParent)
        {
            //Thread Timer - Children
            timerChildrenThread.Tick += new EventHandler(timerChildrenThread_tick);
            timerChildrenThread.Interval = 100; //100 ms = 10 seconds
            timerChildrenThread.Enabled = true;


            var children = testPlan.TestPlanSteps.Where(x => x.OrderParent == orderParent).OrderBy(x => x.Order).ToList();

            Console.WriteLine($"Executando thread children: {children.Count()}");
            
            executingPlanChildren = true;
            var totalRow = children.Count;
            ThreadsChildren = new Thread[totalRow];
            stopwatchChildGridThread = new Stopwatch[totalRow];
            
            var index = 0;
            //ResetChildrenGridExecution(orderParent);
            currentChildrenRow = null;
            
            foreach (var item in children)
            {
                if (stopExecution == true)
                {
                    //stopwatchTotal.Stop();
                    foreach (Stopwatch stopWatch in stopwatchChildGridThread)
                    {
                        if (stopWatch == null) continue;
                        stopWatch.Stop();
                    }

                    //lblDurationTotal.Text = String.Format("{0:00}:{1:00}:{2:00}", timeSpanTotal.Hours, timeSpanTotal.Minutes, timeSpanTotal.Seconds);
                    //stopExecution = false;
                    return;
                };

                int threadIndex = index;
                ThreadsChildren[threadIndex] = new Thread(new ThreadStart(async delegate { await ExecuteChildStepThread(item, threadIndex); }));
                ThreadsChildren[threadIndex].Name = item.Order.ToString();
                //ThreadsChildren[threadIndex].Start();

                index++;
            }

            foreach (var item in ThreadsChildren)
            {
                if (item != null)
                    item.Start();
            }


        }

        private void ShowDialogAddStep(GridEXRow row)
        {
            var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)row.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            var frm = new frmTestPlanAddDialogStep(item);
            frm.ShowDialog();

            if (frm.ExisistData == false) return;

            grdList.Row = row.RowIndex;
            grdList.SetValue("Description", item.Description);
            grdList.SetValue("Delay", item.Delay);

        }

        private void DialogAddStep(TreeNodeMouseClickEventArgs e)
        {
            //var addStepData = new TestPlanAddStepModel
            //{
            //    Order = grdList.RowCount + 1,
            //    TypeStep = BasicFlowEnum.Dialog,
            //    Instruments = testPlan.Instruments,
            //    Description = "",
            //    Delay = 0,
            //    Timeout = 0
            //};

            //var type = modExtension.GetEnumDescription(BasicFlowEnum.Dialog);
            //AddStepData(addStepData, type);

        }

        private void ShowIFAddStep(GridEXRow row)
        {
            var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)row.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;
            
            var frm = new frmTestPlanAddIFStep(item);
            frm.grid = grdList;
            frm.ShowDialog();

            if (frm.ExisistData == false) return;
            
            grdList.Row = row.RowIndex;
            grdList.SetValue("Description", item.Description);
            grdList.SetValue("Delay", item.Delay);

        }

        private void IFAddStep(TreeNodeMouseClickEventArgs e)
        {
            //var addStepData = new TestPlanAddStepModel
            //{
            //    Order = grdList.RowCount + 1,
            //    TypeStep = BasicFlowEnum.IF,
            //    Instruments = testPlan.Instruments,
            //    Description = "",
            //    Delay = 0
            //};

            //var type = modExtension.GetEnumDescription(BasicFlowEnum.IF);
            //AddStepData(addStepData, type);

        }

        private void ShowDelayAddStep(GridEXRow row)
        {

            var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)row.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            var frm = new frmTestPlanAddDelayStep(item);
            frm.ShowDialog();

            if (frm.ExisistData == false) return;

            grdList.Row = row.RowIndex;
            grdList.SetValue("Description", item.Description);
            grdList.SetValue("Delay", item.Delay);

        }

        private void DelayAddStep(TreeNodeMouseClickEventArgs e)
        {
            var listOrder = new List<decimal>();

            foreach (GridEXRow row in grdList.GetDataRows())
            {
                if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value > 0) continue;

                listOrder.Add((decimal)row.Cells["Order"].Value);
            }


            var addStepData = new TestPlanAddStepModel
            {
                Order = listOrder.Count == 0 ? 1 : listOrder.Max() + 1,
                TypeStep = BasicFlowEnum.Delay,
                Instruments = testPlan.Instruments,
                Description = "",
                Delay = 0
            };

            var type = modExtension.GetEnumDescription(BasicFlowEnum.Delay);
            AddStepData(addStepData, type);

        }

        private void CommandAddStep(TreeNodeMouseClickEventArgs e)
        {
            var listOrder = new List<decimal>();

            //foreach (GridEXRow row in grdList.GetDataRows())
            //{
            //    if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value > 0) continue;

            //    listOrder.Add((decimal)row.Cells["Order"].Value);
            //}

            //var addStepData = new TestPlanAddStepModel
            //{
            //    Order = listOrder.Count == 0 ? 1 : listOrder.Max() + 1,
            //    TypeStep = BasicFlowEnum.Command,
            //    Instruments = testPlan.Instruments,
            //    Description = "",
            //    Delay = 0
            //};

            //var type = modExtension.GetEnumDescription(BasicFlowEnum.Command);
            //AddStepData(addStepData, type);

        }

        private void AddCommandStep(TreeNode node)
        {

            var commands = new List<InstrumentCommandBase>();
            var instrumentCommands = testPlan.Instruments.Select(x => x.InstrumentCommands).ToList();

            //foreach (var item in instrumentCommands)
            //{
            //    foreach (var command in item)
            //    {
            //        commands.Add(command);
            //    }
            //}

            //var addStepData = new TestPlanAddStepModel
            //{
            //    Name = node.Text,
            //    Order = grdList.RowCount + 1,
            //    TypeStep = BasicFlowEnum.Command,
            //    Description = $"{node.Parent.Parent.Text}\\{node.Parent.Text}\\{node.Text}",
            //    Instruments = testPlan.Instruments,
            //    IdInstrument = new Guid(node.Parent.Name),
            //    IdCommand = new Guid(node.Name),
            //    Command = commands.Where(x => x.Id == new Guid(node.Name)).FirstOrDefault()
            //};

            //var type = modExtension.GetEnumDescription(BasicFlowEnum.Command);
            //AddStepData(addStepData, type);
        }

        private void ShowCommandAddStep(Guid idCommand, GridEXRow row)
        {

            var commands = new List<InstrumentCommandBase>();
            var instrumentCommands = testPlan.Instruments.Select(x => x.InstrumentCommands).ToList();

            //foreach (var item in instrumentCommands)
            //{
            //    foreach (var command in item)
            //    {
            //        commands.Add(command);
            //    }
            //}

            //var addStepData = new TestPlanAddStepModel
            //{
            //    Order = grdList.RowCount + 1,
            //    TypeStep = BasicFlowEnum.Command,
            //    Instruments = testPlan.Instruments,
            //    IdCommand = idCommand,
            //    Command = commands.Where(x => x.Id == idCommand).FirstOrDefault()
            //};

            //var frm = new frmTestPlanAddCommandStep(addStepData);
            //frm.ShowDialog();

            //if (frm.ExisistData == false) return;

            //grdList.Row = row.RowIndex;
            //grdList.SetValue("Delay", addStepData.Delay);


            //addStepData.Description = frm.TestPlanAddStep.Description;
            //var type = modExtension.GetEnumDescription(BasicFlowEnum.Command);
            //AddStepData(frm.TestPlanAddStep, type);
        }

        private void AddStepData(TestPlanAddStepModel input, string type)
        {
            if (testPlan.TestPlanSteps == null)
                testPlan.TestPlanSteps = new List<TestPlanAddStepModel>();

            input.Description = (input.Description == null || input.Description == "") ? $"{type}-{input.Order.ToString()}" : input.Description;

            testPlan.TestPlanSteps.Add(input);

            var inputGrid = new TestPlanAddStepGridModel
            {
                Image = "",
                Name = input.Name,
                Order = input.Order,
                Type = type,
                TypeStep = input.TypeStep,
                Description = input.Description,
                IdInstrument = input.IdInstrument,
                IdCommand = input.IdCommand,
                Delay = input.Delay,
                Result = "Pass/Fail",
                Duration = "00:00:00"
            };

            //if (type != "Delay" && type != "Command")
            //    GetConditionalDescription(input, inputGrid);


            dataGrid.Add(inputGrid);

            grdList.DataSource = dataGrid;
            grdList.ColumnAutoResize = true;
            grdList.AllowEdit = InheritableBoolean.False;
            grdList.RetrieveStructure();
            grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
            modFunction.FormatGridTestPlanExecution(grdList,null);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            stopExecution = true;
            executingPlan = false;
            executingPlanChildren = false;
            stopwatchTotal.Stop();

            foreach (Stopwatch stopWatch in stopwatchGridThread)
            {
                if (stopWatch == null) continue;
                stopWatch.Stop();
            }

            foreach (Stopwatch stopWatch in stopwatchChildGridThread)
            {
                if (stopWatch == null) continue;
                stopWatch.Stop();
            }

            

            foreach (Thread thread in Threads)
            {
                if (thread == null) continue;
                if (thread.ThreadState == System.Threading.ThreadState.Running ||
                    thread.ThreadState == System.Threading.ThreadState.Stopped ||
                    thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
                    thread.Abort();
                    //thread.Interrupt();
            }

            foreach (Thread thread in ThreadsChildren)
            {
                if (thread == null) continue;
                if (thread.ThreadState == System.Threading.ThreadState.Running ||
                    thread.ThreadState == System.Threading.ThreadState.Stopped ||
                    thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
                    thread.Abort();
                //thread.Interrupt();
            }

            foreach (GridEXRow row in grdList.GetDataRows())
            {
                if (row.Cells["Result"].Text == "Pass/Fail")
                {
                    row.Cells["Result"].Text = "Stoped";
                    row.Cells["Result"].FormatStyle = new GridEXFormatStyle() { FontBold = TriState.True, ForeColor = Color.DarkRed };
                }          
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            stopExecution = true;
            executingPlan = false;
            executingPlanChildren = false;
            stopwatchTotal.Stop();

            foreach (Stopwatch stopWatch in stopwatchGridThread)
            {
                if (stopWatch == null) continue;
                stopWatch.Stop();
            }

            foreach (Stopwatch stopWatch in stopwatchChildGridThread)
            {
                if (stopWatch == null) continue;
                stopWatch.Stop();
            }

            foreach (Thread thread in Threads)
            {
                if (thread == null) continue;
                if (thread.ThreadState == System.Threading.ThreadState.Running ||
                    thread.ThreadState == System.Threading.ThreadState.Stopped ||
                    thread.ThreadState == System.Threading.ThreadState.WaitSleepJoin)
                    thread.Abort();
                    //thread.Interrupt();
            }

            ResetGridExecution();
        }

        private async Task ExecuteStep(TestPlanAddStepModel item, int index)
        {

            stopwatchGrid.Reset();
          
            if (stopExecution == true) return;

            stopwatchGrid.Start();

            var imageLoading = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\loading1.png");
            var imageCheck = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\check.png");
            var result = false;

            currentRow = grdList.GetRow(index);
            currentRow.Cells["Image"].Image = imageLoading;
            currentRow.Cells["Result"].Text = "Executing";
            currentRow.Cells["Result"].FormatStyle = new GridEXFormatStyle() { ForeColor = Color.DarkBlue , FontBold = TriState.True };
            currentRow.RowStyle = new GridEXFormatStyle() { ForeColor = Color.Green , FontBold = TriState.True };


            //if (item.TypeStep == BasicFlowEnum.Dialog)
            //{
            //    var btnText = GetConditionalResponse(item);
            //    var dialog = new frmShowDialogExecutionStep();
            //    dialog.Title = item.DialogTitle;
            //    dialog.Message = item.DialogMessage;
            //    dialog.BtnOKText = btnText["OK"] ;
            //    dialog.BtnNOKText = btnText["NOK"];
            //    dialog.TimeOut = item.Timeout;
            //    dialog.ShowDialog();
            //    await modFunction.Delay(item.Delay);
            //    result = dialog.Result;
            //    if (stopExecution == true) return;

            //}

            //if (item.TypeStep == BasicFlowEnum.IF)
            //{
            //    //await modFunction.Delay(item.Delay);
                
            //    //result = RealizeIFConditionComparator(item);

            //    var resultConditional = RealizeConditionalComparator(item);

            //    result = resultConditional["Result"];

            //    if (resultConditional["Result"] == true && resultConditional["Children"] == true)
            //    {
                    
            //        ExecuteChildrenThread(item.Order);
            //        while (existsChildrenThreadRunning())
            //        {
            //            await Task.Delay(TimeSpan.FromSeconds(1));
            //        }
            //    }
            //    timerChildrenThread.Dispose();
            //    if (stopExecution == true) return;
            //}

            if (item.TypeStep == BasicFlowEnum.Delay)
            {
                await modFunction.Delay(item.Delay);
                result = true;
                if (stopExecution == true) return;
            }

            //if (item.TypeStep == BasicFlowEnum.Command)
            //{
            //    await modFunction.Delay(item.Delay);

            //    var instrument = item.Instruments.Where(x => x.Instrument.Id == item.IdInstrument).FirstOrDefault();   

            //    _visaManager.OpenSession(instrument.Instrument.DeviceConnected);

            //    var instrumentCommand = instrument.InstrumentCommands.Where(x => x.IdInstrument == item.IdInstrument && x.Id == item.IdCommand).FirstOrDefault();


            //    _visaManager.Write(":MEAS:VOLT:DC 2");

            //    var returnCommandSend = _visaManager.Query(instrumentCommand.Command);
                
            //    MessageBox.Show($"Data Device Read - {returnCommandSend}");
            //    _visaManager.Dispose();

            //    result = true;
            //    if (stopExecution == true) return;
            //}

            var x = testPlan.TestPlanSteps.OrderBy(x => x.Order).FirstOrDefault(u => u.Order == item.Order);
            if (x is not null)
                x.Result = result == true? "Passed" : "Failed";

            if (currentRow == null) return;

            if (stopExecution != true && currentRow.Cells["Order"].Value != null && (decimal)currentRow.Cells["Order"].Value == item.Order)
            {
                currentRow.Cells["Image"].Image = imageLoading;

                if (item.DataTrue is not null && item.DataTrue.Delay > 0)
                    await modFunction.Delay((item.DataTrue.Delay));

                if (item.DataTrue is not null && item.DataFalse.Delay > 0)
                    await modFunction.Delay((item.DataTrue.Delay));

                currentRow.Cells["Image"].Image = imageCheck;
                currentRow.Cells["Result"].Text = result == true ? "Passed" : "Failed";
                currentRow.Cells["Result"].FormatStyle = new GridEXFormatStyle() { ForeColor = result == true ? Color.Green : Color.Firebrick, FontBold = TriState.True };
                var time = stopwatchGrid.Elapsed;
                currentRow.Cells["Duration"].Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);
                timeSpanTotal += time;

                currentRow.RowStyle = new GridEXFormatStyle() { ForeColor = Color.DimGray, FontBold = TriState.False };
            }

           

        }

        private async Task ExecuteChildStepThread(TestPlanAddStepModel item, int index)
        {
            GridEXRow gridRow = null;

            executingStepsChildren.Add(item.Order);

            var thread = getRunningChildrenThread(item.Order.ToString());

            if (thread.ThreadState != System.Threading.ThreadState.Running)
                thread.Start();

            foreach (GridEXRow row in grdList.GetDataRows())
            {
                
                if ((decimal)row.Cells["Order"].Value != (decimal)item.Order) continue;
                //gridRow = grdList.GetRow(row.RowIndex);
                gridRow = grdList.GetRow(row.AbsolutePosition - 1);
            }

            if (gridRow == null) return;

           

            if (stopwatchChildGridThread[index] != null)
                stopwatchChildGridThread[index].Reset();

             if (stopExecution == true) return;

            if (stopwatchChildGridThread[index] != null)
                stopwatchChildGridThread[index].Start();

            if(item.Delay > 0)
                Thread.Sleep(((int)item.Delay + 1) * 1000);

            Console.WriteLine($"Index: {gridRow.RowIndex} - Linha: {gridRow.AbsolutePosition} - Order: {gridRow.Cells["Order"].Value} - Item Order: {item.Order} - Type: {item.TypeStep}");

            var imageLoading = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\loading1.png");
            var imageCheck = new Bitmap($@"{System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location).Replace("\\bin\\Debug", "")}\\Resources\\check.png");
            var result = false;

            //var currentChildRow = grdList.GetRow(gridRow.RowIndex);

            Console.WriteLine($"Iniciando thread child: {gridRow.Cells["Order"].Value} - {gridRow.Cells["Order"].Value} - Parent: {gridRow.Cells["OrderParent"].Value}");

            gridRow.Cells["Image"].Image = imageLoading;
            gridRow.Cells["Result"].Text = "Executing";
            gridRow.Cells["Result"].FormatStyle = new GridEXFormatStyle() { ForeColor = Color.DarkBlue, FontBold = TriState.True };
            gridRow.RowStyle = new GridEXFormatStyle() { ForeColor = Color.Green, FontBold = TriState.True };


            //if (item.TypeStep == BasicFlowEnum.Dialog)
            //{
            //    var btnText = GetConditionalResponse(item);
            //    var dialog = new frmShowDialogExecutionStep();
            //    dialog.Title = item.DialogTitle;
            //    dialog.Message = item.DialogMessage;
            //    dialog.BtnOKText = btnText["OK"];
            //    dialog.BtnNOKText = btnText["NOK"];
            //    dialog.TimeOut = item.Timeout;
            //    dialog.ShowDialog();
            //    result = dialog.Result;

            //}

            //if (item.TypeStep == BasicFlowEnum.IF)
            //    result = RealizeIFConditionComparator(item);

            if (item.TypeStep == BasicFlowEnum.Delay)
                result = true;

            //if (item.TypeStep == BasicFlowEnum.Command)
            //    result = true;

            var x = testPlan.TestPlanSteps.OrderBy(x => x.Order).FirstOrDefault(u => u.Order == item.Order);
            if (x is not null)
                x.Result = result == true ? "Passed" : "Failed";

            gridRow.RowStyle = new GridEXFormatStyle() { ForeColor = Color.DimGray, FontBold = TriState.False };
            gridRow.Cells["Image"].Image = imageCheck;
            gridRow.Cells["Result"].Text = result == true ? "Passed" : "Failed";
            gridRow.Cells["Result"].FormatStyle = new GridEXFormatStyle() { ForeColor = result == true ? Color.Green : Color.Firebrick, FontBold = TriState.True };

            if (thread != null && thread.ThreadState == System.Threading.ThreadState.Running)
            {
                Console.WriteLine($"Finalizando thread {thread.Name} - child Order: {item.Order.ToString()}");
                thread.Interrupt();

                //if (stopwatchChildGridThread[index] != null && stopwatchChildGridThread[index].IsRunning)
                //    stopwatchChildGridThread[index].Stop();
            }

            removeChildExecuted(item.Order);

        }

        private Thread getRunningThread(string name)
        {
            return Threads.Where(x => x.Name == name).FirstOrDefault();
        }

        private Thread getRunningChildrenThread(string name)
        {
            return ThreadsChildren.Where(x => x.Name == name).FirstOrDefault();
        }

        private bool existsChildrenThreadRunning()
        {
            var listChild = new List<decimal>();
            foreach (var item in ThreadsChildren)
            {
                Console.WriteLine($"Thread Child {item.Name} - Status: {item.ThreadState} - ListChild: {executingStepsChildren.Count().ToString()}");
                if (item != null && (item.ThreadState == System.Threading.ThreadState.Running || item.ThreadState == System.Threading.ThreadState.WaitSleepJoin))
                    listChild.Add(Convert.ToDecimal(item.Name));
            }

            return listChild.Count > 0 ? true : false;

        }

        private void removeChildExecuted(decimal itemOrder)
        {
            if (executingStepsChildren == null) return;
            if (!executingStepsChildren.Any()) return;

            var itemList = executingStepsChildren.Where(x => x == itemOrder).FirstOrDefault();

            Console.WriteLine($"Removendo child executed: {itemOrder.ToString()} - {itemList.ToString()} - ListChild: {executingStepsChildren.Count().ToString()}");

            if (executingStepsChildren.Contains(itemList))
                executingStepsChildren.Remove(itemList);

            Console.WriteLine($"ListChild: {executingStepsChildren.Count().ToString()}");
        }

        private bool RealizeIFConditionComparator(TestPlanAddStepModel item)
        {

            if (!item.ConditionalsIF.Any()) return true;

            foreach (var conditionals in item.ConditionalsIF)
            {
                foreach (GridEXRow row in grdList.GetDataRows())
                {
                    if ((decimal)row.Cells["Order"].Value != (decimal)conditionals.ConditionalIF) continue;

                    if (conditionals.Equals == ConditionalEqualsEnum.Passar && (string)row.Cells["Result"].Text == "Passed")
                    {
                        if (conditionals.Then == ConditionalThenEnum.Passed || conditionals.Then == ConditionalThenEnum.RunChildren)
                            return true;

                        if (conditionals.Then == ConditionalThenEnum.Failed)
                            return false;
                    }
                       
                    if (conditionals.Equals == ConditionalEqualsEnum.Falhar && (string)row.Cells["Result"].Text == "Failed")
                    {
                        if (conditionals.Then == ConditionalThenEnum.Passed || conditionals.Then == ConditionalThenEnum.RunChildren)
                            return true;

                        if (conditionals.Then == ConditionalThenEnum.Failed)
                            return false;
                    }

                }
            }

            return false;

            //if (item.ConditionalTypeResponse == ConditionalTypeResponseEnum.Text && item.Conditional == ConditionalComparator.Equal)
            //{
            //    if (item.ConditionalStepOrder != null)
            //    {
            //        var data = testPlan.TestPlanSteps.FirstOrDefault(u => u.Order == item.ConditionalStepOrder);
            //        if (data is not null)
            //            return data.Result.ToUpper() == item.ConditionalResponse.ToUpper();
            //    }

            //    if (item.IdConditionalCommand != null)
            //    {
            //        var data = testPlan.TestPlanSteps.FirstOrDefault(u => u.Order == item.ConditionalStepOrder);
            //        //if (data is not null)
            //        //    return data.Result == item.ConditionalResponse;
            //        //TODO: Enviar command e comparar o retorno
            //    }
            //}

            //if (item.ConditionalTypeResponse == ConditionalTypeResponseEnum.Text && item.Conditional == ConditionalComparator.Contains)
            //{
            //    if (item.ConditionalStepOrder != null)
            //    {
            //        var data = testPlan.TestPlanSteps.FirstOrDefault(u => u.Order == item.ConditionalStepOrder);
            //        if (data is not null)
            //            return data.Result.ToUpper().Contains(item.ConditionalResponse.ToUpper());
            //    }
            //}

            //if (item.ConditionalTypeResponse == ConditionalTypeResponseEnum.Text && item.Conditional == ConditionalComparator.Different)
            //{
            //    if (item.ConditionalStepOrder != null)
            //    {
            //        var data = testPlan.TestPlanSteps.FirstOrDefault(u => u.Order == item.ConditionalStepOrder);
            //        if (data is not null)
            //            return data.Result.ToUpper() != item.ConditionalResponse.ToUpper();
            //    }
            //}


            //return true;
        }

        private Dictionary<string,bool> RealizeConditionalComparator(TestPlanAddStepModel item)
        {
           

            var result = new Dictionary<string,bool>();
            result.Add("Result", true);
            result.Add("Children", false);

            if (item.ConditionalsIF == null) return result;
            if (!item.ConditionalsIF.Any()) return result;

            foreach (var conditionals in item.ConditionalsIF)
            {
                foreach (GridEXRow row in grdList.GetDataRows())
                {
                    if ((decimal)row.Cells["Order"].Value != (decimal)conditionals.ConditionalIF) continue;

                    if (conditionals.Equals == ConditionalEqualsEnum.Passar && (string)row.Cells["Result"].Text == "Passed")
                    {
                        if (conditionals.Then == ConditionalThenEnum.Passed)
                            result["Result"] = true;

                        if (conditionals.Then == ConditionalThenEnum.Failed)
                            result["Result"] = false;

                        if (conditionals.Then == ConditionalThenEnum.RunChildren)
                            result["Children"] = true;
                    }

                    if (conditionals.Equals == ConditionalEqualsEnum.Falhar && (string)row.Cells["Result"].Text == "Failed")
                    {
                        if (conditionals.Then == ConditionalThenEnum.Passed)
                            result["Result"] = true;

                        if (conditionals.Then == ConditionalThenEnum.Failed)
                            result["Result"] = false;

                        if (conditionals.Then == ConditionalThenEnum.RunChildren)
                            result["Children"] = true;
                    }
                }
            }
            
            return result;
        }

        private void trvMain_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var nodeSelected = trvMain.SelectedNode;

            if (nodeSelected == null) return;

            if(nodeSelected.Parent != null)
            {
                if (MessageBox.Show("Would you like to delete item?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (nodeSelected.Parent != null && nodeSelected.Parent.Text == "DUTs")
                    {
                        modFunction.RemoveNode(trvMain.Nodes, trvMain.SelectedNode, testPlan.Duts);
                        return;
                    }
                        
                    if (nodeSelected.Parent != null && nodeSelected.Parent.Text == "Instruments")
                    {
                        modFunction.RemoveNodeInstrument(trvMain.Nodes, trvMain.SelectedNode, testPlan.Instruments);
                        return;
                    }
  
                }
            }

            MessageBox.Show("This item is not allowed to remove!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public List<InstrumentCommandBase> LoadInsturmentCommands(Guid IdInstrument)
        {
            return _instrumentService.GetCommand(IdInstrument);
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
                    if (MessageBox.Show($"Would you like to delete row: {grdList.CurrentRow.Cells["order"].Value.ToString()}", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        removeChildExecuted((decimal)grdList.CurrentRow.Cells["order"].Value);
                        grdList.CurrentRow.Delete();
                        if (grdList.RowCount == 0)
                        {
                            grdList.Refresh();
                            return;
                        }
                        
                        var order = 1;
                        
                        foreach (GridEXRow row in grdList.GetDataRows())
                        {
                            grdList.Row = row.RowIndex;
                            grdList.SetValue("Order", order.ToString());
                            grdList.CurrentRow.Cells["Order"].Text = order.ToString();
                            //row.Cells["Order"].Text = order.ToString();
                            order++;
                        }

                        GridEXSortKey sortKey;
                        GridEXColumn column;
                        grdList.RootTable.SortKeys.Clear();
                        column = grdList.RootTable.Columns["Order"];
                        sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
                        grdList.RootTable.SortKeys.Add(sortKey);
                        grdList.Refetch();
                    }
                        
                    break;
                case "Settings":

                    //if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.Command.ToString())
                    //{
                    //    ShowCommandAddStep(new Guid(grdList.CurrentRow.Cells["IdCommand"].Value.ToString()), grdList.CurrentRow);
                    //}

                    if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.Delay.ToString())
                    {
                        ShowDelayAddStep(grdList.CurrentRow);
                    }

                    //if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.IF.ToString())
                    //{
                    //    ShowIFAddStep(grdList.CurrentRow);
                    //}

                    //if (grdList.CurrentRow.Cells["TypeStep"].Value.ToString() == BasicFlowEnum.Dialog.ToString())
                    //{
                    //    ShowDialogAddStep(grdList.CurrentRow);
                    //}








                    //switch (grdList.CurrentRow.Cells["Type"].Value.ToString())
                    //{
                    //    case "Command": 
                    //        break;
                    //    default:
                    //        break;
                    //}







                    break;
                    //case "settings":
                    //    VisualizarDocumentoBD(grdArquivo.CurrentRow.Cells["arquivo"].Value.ToString(), grdArquivo.CurrentRow.Cells["extensao"].Value.ToString());
                    //    break;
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

        private void hidePanelSettingsStep()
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

        private void showPanelSettingsStep()
        {
            //panelSettingStep.Visible = panelSettingStep.Visible == false ? true : false;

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
            var item = testPlan.TestPlanSteps.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            if (item.ConditionalsIF == null)
                item.ConditionalsIF = new List<TestPlanAddStepSettingsConditionalIFModel>();


            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Delay")
                modFunction.AddControl(panelSettingStep, new usrDelaySettingsStep("", item.Description,
                                                                                  item.Delay,
                                                                                  item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
                                                                                  //item.Instruments,
                                                                                  grdList,
                                                                                  item.Order,
                                                                                  item.OrderParent));

            //if ((string)grdList.CurrentRow.Cells["Type"].Value == "Command")
            //    modFunction.AddControl(panelSettingStep, new usrCommandSettingsStep(item.Description,
            //                                                                        item.Delay,
            //                                                                        item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
            //                                                                        item.Instruments,
            //                                                                        grdList,
            //                                                                        item.Order,
            //                                                                        item.OrderParent));

            //if ((string)grdList.CurrentRow.Cells["Type"].Value == "IF")
            //    modFunction.AddControl(panelSettingStep, new usrIFSettingsStep(item.Description,
            //                                                                   item.Delay,
            //                                                                   item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
            //                                                                   item.Instruments, 
            //                                                                   item.ConditionalsIF,
            //                                                                   grdList,
            //                                                                   item.Order));

            if ((string)grdList.CurrentRow.Cells["Type"].Value == "Dialog")
                modFunction.AddControl(panelSettingStep, new usrDialogSettingsStep(item.Name,
                                                                                  item.Delay,
                                                                                  item.Timeout,
                                                                                  item.DialogTitle,
                                                                                  item.DialogMessage,
                                                                                  item.CommandParent != null ? item.CommandParent.Id : Guid.Empty,
                                                                                  item.IfYesOkDialog,
                                                                                  item.IfNoCancelDialog,
                                                                                  item.DialogResponse,
                                                                                  grdList,
                                                                                  item.Order,
                                                                                  item.OrderParent));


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

                if (usrControl.Name == "usrDelaySettingsStep") SaveStepSettingsDelayControl(rowIndex, usrControl);

                if (usrControl.Name == "usrCommandSettingsStep") SaveStepSettingsCommandControl(rowIndex, usrControl);

                if (usrControl.Name == "usrIFSettingsStep") SaveStepSettingsIFControl(rowIndex, usrControl);

                if (usrControl.Name == "usrDialogSettingsStep") SaveStepSettingsDialogControl(rowIndex, usrControl);

            }

            panelSettingStep.Controls.Clear();

        }

        private void SaveStepSettingsDelayControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
            //GridEXRow gridRow = grdList.GetRow(rowIndex - 1);
            //grdList.Row = rowIndex;

            //GridEXRow gridRow = grdList.GetRow(currentRowUpdateStep.RowIndex);
            //grdList.Row = rowIndex;

            //var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)gridRow.Cells["Order"].Value).FirstOrDefault();
            var item = testPlan.TestPlanSteps.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault(); 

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

                    if (item.IsUpdate)
                    {
                        if (item.OrderParent != -1)
                            grdList.SetValue("OrderParent", item.OrderParent);

                        continue;
                    }

                    if (item.OrderParent != -1)
                    {
                        var listOrderParent = new List<decimal>();
                        foreach (GridEXRow row in grdList.GetDataRows())
                        {
                            if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                                listOrderParent.Add((decimal)row.Cells["Order"].Value);
                        }

                        decimal childOrder = listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max();
                        childOrder += (decimal)0.1;

                        grdList.SetValue("OrderParent", item.OrderParent);
                        grdList.SetValue("Order", childOrder);
                        item.Order = childOrder;
                        item.IsUpdate = true;

                    }
                   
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

            GridEXSortKey sortKey;
            GridEXColumn column;
            grdList.RootTable.SortKeys.Clear();
            column = grdList.RootTable.Columns["Order"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            grdList.RootTable.SortKeys.Add(sortKey);
            grdList.Refetch();
            panelSettingStep.Controls.Clear();
            ResizePanelExecution();
        }

        private void SaveStepSettingsCommandControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
            var item = testPlan.TestPlanSteps.Where(x => (decimal)x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;
            
            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtDescription")
                {
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtCommand")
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

                    if (item.IsUpdate)
                    {
                        if (item.OrderParent != -1)
                            grdList.SetValue("OrderParent", item.OrderParent);

                        continue;
                    }

                    if (item.OrderParent != -1)
                    {
                        var listOrderParent = new List<decimal>();
                        foreach (GridEXRow row in grdList.GetDataRows())
                        {
                            if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                                listOrderParent.Add((decimal)row.Cells["Order"].Value);
                        }

                        decimal childOrder = listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max();
                        childOrder += (decimal)0.1;

                        grdList.SetValue("OrderParent", item.OrderParent);
                        grdList.SetValue("Order", childOrder);
                        item.Order = childOrder;
                        item.IsUpdate = true;

                    }
                }
            }

            GridEXSortKey sortKey;
            GridEXColumn column;
            grdList.RootTable.SortKeys.Clear();
            column = grdList.RootTable.Columns["Order"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            grdList.RootTable.SortKeys.Add(sortKey);
            grdList.Refetch();
            panelSettingStep.Controls.Clear();
            ResizePanelExecution();
        }

        private void SaveStepSettingsDialogControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);
            
            var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "txtName")
                {
                    item.Name = inputControls.Text;
                    item.Description = inputControls.Text;
                    grdList.SetValue("Description", item.Description);
                }

                if (name == "txtDelay")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Delay = (decimal)inputTxt.Value;
                    grdList.SetValue("Delay", item.Delay);
                }

                if (name == "txtTimeout")
                {
                    NumericEditBox inputTxt = (NumericEditBox)inputControls;
                    item.Timeout = (decimal)inputTxt.Value;
                }

                if (name == "cboConditionalParent")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                    item.OrderParent = orderParent;

                    if (item.IsUpdate)
                    {
                        if (item.OrderParent != -1)
                            grdList.SetValue("OrderParent", item.OrderParent);

                        continue;
                    }

                    if (item.OrderParent != -1)
                    {
                        var listOrderParent = new List<decimal>();
                        foreach (GridEXRow row in grdList.GetDataRows())
                        {
                            if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                                listOrderParent.Add((decimal)row.Cells["Order"].Value);
                        }

                        decimal childOrder = listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max();
                        childOrder += (decimal)0.1;

                        grdList.SetValue("OrderParent", item.OrderParent);
                        grdList.SetValue("Order", childOrder);
                        item.Order = childOrder;
                        item.IsUpdate = true;

                    }


                }

                if (name == "txtTitle")
                {
                    item.DialogTitle = inputControls.Text;
                }

                if (name == "txtMessage")
                {
                    item.DialogMessage = inputControls.Text;
                }

                if (name == "cboIfYesOk")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    item.IfYesOkDialog = (IfYesOkEnum)(inputCombo.SelectedIndex == -1 ? 1 : inputCombo.SelectedValue);
                }

                if (name == "cboIfNoCancel")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    item.IfNoCancelDialog = (IfNoCancelEnum)(inputCombo.SelectedIndex == -1 ? 1 : inputCombo.SelectedValue);
                }

                if (name == "cboButtonType")
                {
                    UIComboBox inputCombo = (UIComboBox)inputControls;
                    item.DialogResponse = (ConditionalTestPlanResponseEnum)(inputCombo.SelectedIndex == -1 ? 1 : inputCombo.SelectedValue);
                }

            }

            GridEXSortKey sortKey;
            GridEXColumn column;
            grdList.RootTable.SortKeys.Clear();
            column = grdList.RootTable.Columns["Order"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            grdList.RootTable.SortKeys.Add(sortKey);
            grdList.Refetch();
            panelSettingStep.Controls.Clear();
            ResizePanelExecution();
        }

        private void SaveStepSettingsIFControl(int rowIndex, Control usrControl)
        {
            grdList.GetRow(rowIndex);

            var item = testPlan.TestPlanSteps.Where(x => x.Order == (decimal)grdList.CurrentRow.Cells["Order"].Value).OrderBy(x => x.Order).FirstOrDefault();

            if (item == null) return;

            Control.ControlCollection controlItens = usrControl.Controls;

            foreach (Control inputControls in controlItens)
            {
                var name = inputControls.Name;
                var inputPrefix = inputControls.Name.Substring(0, 3);
                if (inputPrefix == "lbl" || inputPrefix == "btn") continue;

                if (name == "grpSettings")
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

                        if (nameChild == "cboConditionalParent")
                        {
                            UIComboBox inputCombo = (UIComboBox)inputControls;
                            var orderParent = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                            item.OrderParent = orderParent;

                            if (item.IsUpdate)
                            {
                                if (item.OrderParent != -1)
                                    grdList.SetValue("OrderParent", item.OrderParent);

                                continue;
                            }

                            if (item.OrderParent != -1)
                            {
                                var listOrderParent = new List<decimal>();
                                foreach (GridEXRow row in grdList.GetDataRows())
                                {
                                    if (row.Cells["OrderParent"].Value != null && (decimal)row.Cells["OrderParent"].Value == item.OrderParent)
                                        listOrderParent.Add((decimal)row.Cells["Order"].Value);
                                }

                                decimal childOrder = listOrderParent.Count == 0 ? item.OrderParent : listOrderParent.Max();
                                childOrder += (decimal)0.1;

                                grdList.SetValue("OrderParent", item.OrderParent);
                                grdList.SetValue("Order", childOrder);
                                item.Order = childOrder;
                                item.IsUpdate = true;

                            }
                        }

                        if (nameChild == "cboConditionalEquals")
                        {
                            UIComboBox inputCombo = (UIComboBox)inputControls;
                            var conditionalEquals = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                            item.ConditionalEqualsEnum = (ConditionalEqualsEnum)conditionalEquals;
                        }

                        if (nameChild == "cboConditionalThen")
                        {
                            UIComboBox inputCombo = (UIComboBox)inputControls;
                            var conditionalThen = inputCombo.SelectedIndex == -1 ? -1 : (decimal)inputCombo.SelectedValue;
                            item.ConditionalThenEnum = (ConditionalThenEnum)conditionalThen;
                        }

                    }
                }

            }

            GridEXSortKey sortKey;
            GridEXColumn column;
            grdList.RootTable.SortKeys.Clear();
            column = grdList.RootTable.Columns["Order"];
            sortKey = new GridEXSortKey(column, Janus.Windows.GridEX.SortOrder.Ascending);
            grdList.RootTable.SortKeys.Add(sortKey);
            grdList.Refetch();
            panelSettingStep.Controls.Clear();
            ResizePanelExecution();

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

        private void lblTestPlanDescription_Click(object sender, EventArgs e)
        {

        }
    }
}
