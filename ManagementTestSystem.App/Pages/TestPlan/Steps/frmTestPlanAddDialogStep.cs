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
    public partial class frmTestPlanAddDialogStep : Form
    {
        public TestPlanAddStepModel TestPlanAddStep;
        public bool ExisistData = false;
        public frmTestPlanAddDialogStep(TestPlanAddStepModel testPlanAddStep)
        {
            InitializeComponent();
            TestPlanAddStep = testPlanAddStep;
            CleanConditionalControls();
        }

        private void frmTestPlanAddDialogStep_Load(object sender, EventArgs e)
        {
            ConfigureForm();
        }

        private void ConfigureForm()
        {
            LoadCombo();

            txtOrder.Text = TestPlanAddStep.Order.ToString();
            txtDescription.Text = TestPlanAddStep.Description;

            if (TestPlanAddStep.CommandParent != null && TestPlanAddStep.CommandParent.Id != Guid.Empty)
                cboConditionalParent.SelectedValue = TestPlanAddStep.CommandParent.Id;

            if (TestPlanAddStep.DialogResponse != null)
                cboResponse.SelectedValue = TestPlanAddStep.DialogResponse;

            txtMessage.Text = TestPlanAddStep.DialogMessage;

            //if (TestPlanAddStep.DataTrue != null)
            //{
            //    txtConditionalIFMessageTrue.Text = TestPlanAddStep.DataTrue.Message;
            //    txtDelayTrue.Value = TestPlanAddStep.DataTrue.Delay;
            //    chkAbortTrue.Checked = TestPlanAddStep.DataTrue.Abort;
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
            modFunction.LoadComboInstrumentCommand(cboConditionalParent, TestPlanAddStep.Instruments);
            modFunction.LoadComboEnum<ConditionalTestPlanResponseEnum>(cboResponse);
            modFunction.LoadComboInstrumentCommand(cboConditionalIFCommandTrue, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboConditionalIFCommandFalse, TestPlanAddStep.Instruments);
            //modFunction.LoadComboInstrumentCommand(cboCommandTrue, TestPlanAddStep.Instruments);
            //modFunction.LoadComboInstrumentCommand(cboCommandFalse, TestPlanAddStep.Instruments);

        }

        private void CleanConditionalControls()
        {
           // cboCommandTrue.SelectedIndex = -1;
            //cboCommandFalse.SelectedIndex = -1;
           // cboResponse.SelectedValue = ConditionalTestPlanResponseEnum.YESNO;
          //  txtMessageFalse.Text = "";
         //   txtMessageTrue.Text = "";
            txtMessage.Text = "";
         //   chkAbortFalse.Checked = false;
         //   chkAbortTrue.Checked = false;
            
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
            TestPlanAddStep.DialogResponse = cboResponse.SelectedIndex == -1 ? ConditionalTestPlanResponseEnum.YESNO : (ConditionalTestPlanResponseEnum)cboResponse.SelectedValue;
            TestPlanAddStep.DialogMessage = txtMessage.Text;
            TestPlanAddStep.Result = "";
            TestPlanAddStep.Delay = (decimal)txtDelay.Value;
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
