using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.Steps
{
    public partial class frmTestPlanAddCommandStep : Form
    {
        public TestPlanAddStepModel TestPlanAddStep;
        public bool ExisistData = false;
        public GridEX grid = null;
        public frmTestPlanAddCommandStep(TestPlanAddStepModel testPlanAddStep)
        {
            InitializeComponent();
            TestPlanAddStep = testPlanAddStep;
        }

        private void frmTestPlanAddIFStep_Load(object sender, EventArgs e)
        {
            ConfigureForm();
            CleanConditionalControls();
        }

        private void ConfigureForm()
        {
            txtOrder.Text = (TestPlanAddStep.Order++).ToString();
            txtDescription.Text = $" {TestPlanAddStep.Command.Interface.Identifier}  {TestPlanAddStep.Command.Interface.Code} - {TestPlanAddStep.Command.Description}";
            txtDescription.Focus();
            LoadCombo();
            cboCommand.SelectedValue = TestPlanAddStep.IdCommand.ToString();
            cboCommand.Enabled = false;
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            ExisistData = false;
            this.Dispose();
        }

        private void btnBack_Click(object sender, System.EventArgs e)
        {
            ExisistData = false;
            this.Dispose();
        }


        private void LoadCombo()
        {
            modFunction.LoadComboInstrumentCommand(cboConditionalParent, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboCommand, TestPlanAddStep.Instruments);
        }

        private void CleanConditionalControls()
        {
            
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            var instrument = new List<InstrumentModel>();
            var instrumentCommands = new List<List<InstrumentCommandBase>>();
            var commands = new List<InstrumentCommandBase>();

            instrument = TestPlanAddStep.Instruments;
            instrumentCommands = instrument.Select(x => x.InstrumentCommands).ToList();

            foreach (var item in instrumentCommands)
            {
                foreach (var command in item)
                {
                    commands.Add(command);
                }
            }

            TestPlanAddStep.Order = Int16.Parse(txtOrder.Text);
            TestPlanAddStep.Description = txtDescription.Text;
            var idCommandParent = cboConditionalParent.SelectedIndex == -1 ? Guid.Empty :  new Guid(cboConditionalParent.SelectedValue.ToString());
            TestPlanAddStep.CommandParent = commands.Where(x => x.Id == idCommandParent).FirstOrDefault();
            var idConditionalCommand = cboCommand.SelectedIndex == -1 ? Guid.Empty : new Guid(cboCommand.SelectedValue.ToString());
            TestPlanAddStep.IdCommand = idConditionalCommand;
            TestPlanAddStep.Command = commands.Where(x => x.Id == idConditionalCommand).FirstOrDefault();
            TestPlanAddStep.Delay = (decimal)txtDelay.Value;
            TestPlanAddStep.Result = "";

            ExisistData = true;

            this.Dispose();
        }

    }
}
