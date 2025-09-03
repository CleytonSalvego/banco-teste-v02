using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ManagementTestSystem.App.Pages.TestPlan.Steps
{
    public partial class frmTestPlanAddIFStep : Form
    {
        public TestPlanAddStepModel TestPlanAddStep;
        public bool ExisistData = false;
        public GridEX grid = null;
        public frmTestPlanAddIFStep(TestPlanAddStepModel testPlanAddStep)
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
            LoadCombo();

            txtOrder.Text = TestPlanAddStep.Order.ToString();
            txtDescription.Text = TestPlanAddStep.Description;
            
            if (TestPlanAddStep.CommandParent != null && TestPlanAddStep.CommandParent.Id != Guid.Empty)
                cboConditionalParent.SelectedValue = TestPlanAddStep.CommandParent.Id;

            if (TestPlanAddStep.ConditionalStepOrder != null)
                cboStep.SelectedValue = TestPlanAddStep.ConditionalStepOrder;

            if (TestPlanAddStep.IdConditionalCommand != null && TestPlanAddStep.IdConditionalCommand != Guid.Empty)
                cboCommand.SelectedValue = TestPlanAddStep.IdConditionalCommand;

            if (TestPlanAddStep.ConditionalTypeResponse != null)
                cboTypeResponse.SelectedValue = TestPlanAddStep.ConditionalTypeResponse;

            if (TestPlanAddStep.Conditional != null)
                cboConditional.SelectedValue = TestPlanAddStep.Conditional;

            txtResponse.Text = TestPlanAddStep.ConditionalResponse;
            
            //if(TestPlanAddStep.DataTrue != null)
            //{
            //    txtConditionalIFMessageTrue.Text = TestPlanAddStep.DataTrue.Message;
            //    //txtDelayTrue.Value = TestPlanAddStep.DataTrue.Delay;
            //    //chkAbortTrue.Checked = TestPlanAddStep.DataTrue.Abort;
            //    if (TestPlanAddStep.DataTrue.Command != null)
            //        cboCommandTrue.SelectedValue = TestPlanAddStep.DataTrue.Command;
            //}

            //if (TestPlanAddStep.DataFalse != null)
            //{
            //    txtConditionalIFMessageFalse.Text = TestPlanAddStep.DataFalse.Message;
            //    txtDelayFalse.Value = TestPlanAddStep.DataFalse.Delay;
            //    chkAbortFalse.Checked = TestPlanAddStep.DataFalse.Abort;
            //    if (TestPlanAddStep.DataFalse.Command != null)
            //        cboCommandFalse.SelectedValue = TestPlanAddStep.DataFalse.Command;
            //}
            
            txtDescription.Focus();
            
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
            modFunction.LoadComboEnum<ConditionalTypeResponseEnum>(cboTypeResponse);
            modFunction.LoadComboEnum<ConditionalComparator>(cboConditional);
            modFunction.LoadComboStepsGrid(grid, cboStep);
            modFunction.LoadComboInstrumentCommand(cboConditionalParent, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboCommand, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboConditionalIFCommandTrue, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboConditionalIFCommandFalse, TestPlanAddStep.Instruments);
            //modFunction.LoadComboInstrumentCommand(cboCommandTrue, TestPlanAddStep.Instruments);
            //modFunction.LoadComboInstrumentCommand(cboCommandFalse, TestPlanAddStep.Instruments);

        }

        private void CleanConditionalControls()
        {
            //cboCommandTrue.SelectedIndex = -1;
            //cboCommandFalse.SelectedIndex = -1;
            //txtMessageFalse.Text = "";
            //txtMessageTrue.Text = "";
            //chkAbortFalse.Checked = false;
            //chkAbortTrue.Checked = false;
            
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
            TestPlanAddStep.ConditionalStepOrder = cboStep.SelectedIndex == -1 ? null : (int)cboStep.SelectedValue;
            TestPlanAddStep.ConditionalStepDescription = cboStep.SelectedIndex == -1 ? null : cboStep.Text;
            var idConditionalCommand = cboCommand.SelectedIndex == -1 ? Guid.Empty : new Guid(cboCommand.SelectedValue.ToString());
            TestPlanAddStep.IdConditionalCommand = idConditionalCommand;
            TestPlanAddStep.ConditionalCommand = commands.Where(x => x.Id == idConditionalCommand).FirstOrDefault();
            TestPlanAddStep.ConditionalTypeResponse = cboTypeResponse.SelectedIndex == -1 ? null : (ConditionalTypeResponseEnum)cboTypeResponse.SelectedValue;
            TestPlanAddStep.Conditional = cboConditional.SelectedIndex == -1 ? null : (ConditionalComparator)cboConditional.SelectedValue;
            TestPlanAddStep.ConditionalResponse = txtResponse.Text;
            TestPlanAddStep.Delay = (decimal)txtDelay.Value;
            TestPlanAddStep.Result = "";
            GetData(TestPlanAddStep, commands);

            ExisistData = true;

            this.Dispose();
        }

        private void GetData(TestPlanAddStepModel TestPlanAddStep, List<InstrumentCommandBase> commands)
        {
            //var IdCommandTrue = cboCommandTrue.SelectedIndex == -1 ? Guid.Empty : new Guid(cboCommandTrue.SelectedValue.ToString());
            //var IdCommandFalse = cboCommandFalse.SelectedIndex == -1 ? Guid.Empty : new Guid(cboCommandFalse.SelectedValue.ToString());
            //var conditionalTrue = new TestPlanAddStepConditionalBase
            //{
            //    Message = txtMessageTrue.Text,
            //    Command = IdCommandTrue == Guid.Empty ? null : commands.Where(x => x.Id == IdCommandTrue).FirstOrDefault(),
            //    Abort = chkAbortTrue.Checked,
            //    Delay =  (decimal)txtDelayTrue.Value
            //};

            //var conditionalFalse = new TestPlanAddStepConditionalBase
            //{
            //    Message = txtMessageFalse.Text,
            //    Command = IdCommandFalse == Guid.Empty ? null : commands.Where(x => x.Id == IdCommandFalse).FirstOrDefault(),
            //    Abort = chkAbortFalse.Checked,
            //    Delay = (decimal)txtDelayFalse.Value,
            //};

            //TestPlanAddStep.DataTrue = conditionalTrue;
            //TestPlanAddStep.DataFalse = conditionalFalse;
        }

        
    }
}
