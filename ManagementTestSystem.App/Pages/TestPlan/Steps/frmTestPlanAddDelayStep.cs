using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.Steps
{
    public partial class frmTestPlanAddDelayStep : Form
    {
        public TestPlanAddStepModel TestPlanAddStep;
        public bool ExisistData = false;
        public frmTestPlanAddDelayStep(TestPlanAddStepModel testPlanAddStep)
        {
            InitializeComponent();
            TestPlanAddStep = testPlanAddStep;
            ConfigureForm();
        }

        private void frmTestPlanAddDelayStep_Load(object sender, EventArgs e)
        {
            ConfigureForm();
        }

        private void ConfigureForm()
        {
            txtOrder.Text = TestPlanAddStep.Order.ToString();
            txtDescription.Text = TestPlanAddStep.Description;
            txtDelay.Value = TestPlanAddStep.Delay;
            txtDescription.Focus();
            LoadCombo();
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
            TestPlanAddStep.Delay = (decimal)txtDelay.Value;
            TestPlanAddStep.Result = "";

            ExisistData = true;

            this.Dispose();
        }

       
    }
}
