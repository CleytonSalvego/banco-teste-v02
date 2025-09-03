using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan
{
    public partial class frmTestPlanCreate : Form
    {
        private readonly IDutService _dutService;
        private readonly IInstrumentService _instrumentService;

        List<TestPlanInstrumentModel> instrumentList = new List<TestPlanInstrumentModel>();
        List<DutBase> dutList = new List<DutBase>();
        public TestPlanBase testPlan = new TestPlanBase();

        List<TestPlanCreateSelectNode> testPlanCreateSelectNodeList = new List<TestPlanCreateSelectNode>();
        List<DutBase> dutListNodeSelected = new List<DutBase>();

        public frmTestPlanCreate(IDutService dutService, IInstrumentService instrumentService)
        {
            InitializeComponent();
            _dutService = dutService;
            _instrumentService = instrumentService;
            LoadDutTreeView();
            LoadInstrumentTreeView();
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }




        private void LoadDutTreeView()
        {
            dutList.Clear();
            trvDUT.Nodes.Clear();
            trvDUT.CheckBoxes = true;

            dutList = LoadDuts();

            foreach (var item in dutList)
            {
                trvDUT.Nodes.Add(item.Id.ToString(), item.Name);
            }

            trvDUT.ExpandAll();
        }

        private void LoadInstrumentTreeView()
        {
            instrumentList = LoadInstruments();

            trvInstrument.Nodes.Clear();
            trvInstrument.CheckBoxes = true;
            foreach (var item in instrumentList)
            {
                
                TreeNode rootNode = trvInstrument.Nodes.Add(item.Instruments.Instrument.Id.ToString(), item.Instruments.Instrument.Name);
                ColorNode(rootNode, Color.DimGray, Color.DimGray, false, true);
                if (item.Instruments.InstrumentCommands.Any())
                {
                    foreach (var command in item.Instruments.InstrumentCommands)
                    {
                        rootNode.Nodes.Add(command.Id.ToString(), $"{command.Description}");
                    }
                }
            }

            trvInstrument.ExpandAll();
        }

        public List<DutBase> LoadDuts()
        {
            return _dutService.GetAll();
        }

        public List<TestPlanInstrumentModel> LoadInstruments()
        {
           var instrument = new List<TestPlanInstrumentModel>();

            //var data =  _instrumentService.GetAll();

            //if (data == null) return instrument;

            //foreach (var item in data)
            //{
            //    var instrumentCommands = LoadInsturmentCommands(item.Id);

            //    var input = new TestPlanInstrumentModel
            //    {
            //        Instruments = new InstrumentModel
            //        {
            //            Instrument = item,
            //            InstrumentCommands = instrumentCommands
            //        }
            //    };

            //    instrument.Add(input);

            //}

            return instrument;

           
        }

        public List<InstrumentCommandBase> LoadInsturmentCommands(Guid IdInstrument)
        {
            return _instrumentService.GetCommand(IdInstrument);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            testPlan.Name = txtName.Text;
            testPlan.Description = txtDescription.Text;
            testPlan.Duts = dutListNodeSelected;
            testPlan.Instruments = new List<InstrumentModel>();

            foreach (var item in testPlanCreateSelectNodeList)
            {

                if (!testPlan.Instruments.Where(x => x.Instrument.Id == item.IdInstrument).Any())
                {
                    var input = new InstrumentModel();
                    input.InstrumentCommands = new List<InstrumentCommandBase>();
                    
                    var instruments = instrumentList.Where(x => x.Instruments.Instrument.Id == item.IdInstrument).FirstOrDefault();
                    input.Instrument = instruments.Instruments.Instrument;

                    if (instruments.Instruments.InstrumentCommands.Where(x => x.Id == item.IdInstrumentCommand).Any())
                    {
                        var command = instruments.Instruments.InstrumentCommands.Where(x => x.Id == item.IdInstrumentCommand).FirstOrDefault();
                        if (command != null)
                            input.InstrumentCommands.Add(command);
                    }
                    testPlan.Instruments.Add(input);
                }
                else
                {
                    foreach (var instrument in testPlan.Instruments)
                    {
                        if (instrument.Instrument.Id == item.IdInstrument)
                        {
                            var instruments = instrumentList.Where(x => x.Instruments.Instrument.Id == item.IdInstrument).FirstOrDefault();
                            if (instruments.Instruments.InstrumentCommands.Where(x => x.Id == item.IdInstrumentCommand).Any())
                            {
                                var command = instruments.Instruments.InstrumentCommands.Where(x => x.Id == item.IdInstrumentCommand).FirstOrDefault();
                                if (command != null)
                                    instrument.InstrumentCommands.Add(command);
                            }

                        }

                    }

                }


               
            }

            this.Dispose();
        }

        private List<String> CheckedNames(TreeNodeCollection trvNode)
        {
            List<String> aResult = new List<String>();

            if (trvNode != null)
            {
                foreach (TreeNode aNode in trvNode)
                {
                    if (aNode.Checked)
                    {
                        aResult.Add(aNode.Text);
                    }

                    aResult.AddRange(CheckedNames(aNode.Nodes));
                }
            }

            return aResult;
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

        private void trvInstrument_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

            if (e.Node.Parent == null)
            {
                e.Node.Checked = false;
                return;
            }

            if (e.Node.Checked)
            {
                var command = testPlanCreateSelectNodeList.Where(x => x.IdInstrumentCommand == new Guid(e.Node.Name)).FirstOrDefault();
                if (command == null)
                {
                    var item = new TestPlanCreateSelectNode
                    {
                        IdInstrument = new Guid(e.Node.Parent.Name),
                        IdInstrumentCommand = new Guid(e.Node.Name),
                    };

                    testPlanCreateSelectNodeList.Add(item);
                }
            }
            else
            {
                var itemToRemove = testPlanCreateSelectNodeList.Where(x => x.IdInstrumentCommand == new Guid(e.Node.Name)).FirstOrDefault();
                if (itemToRemove != null)
                    testPlanCreateSelectNodeList.Remove(itemToRemove);
            }
        }

        private void trvDUT_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Checked)
            {
                var itemDut = dutListNodeSelected.Where(x => x.Id == new Guid(e.Node.Name)).FirstOrDefault();
                if (itemDut == null)
                {
                    var itemDutChecked = dutList.Where(x => x.Id == new Guid(e.Node.Name)).FirstOrDefault();
                    if (itemDutChecked != null)
                        dutListNodeSelected.Add(itemDutChecked);
                }
            }
            else
            {
                var itemToRemove = dutListNodeSelected.Where(x => x.Id == new Guid(e.Node.Name)).FirstOrDefault();
                if (itemToRemove != null)
                    dutListNodeSelected.Remove(itemToRemove);
            }
        }
    }
}
