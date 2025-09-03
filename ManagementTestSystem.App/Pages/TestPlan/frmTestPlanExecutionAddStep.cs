using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan
{
    public partial class frmTestPlanExecutionAddStep : Form
    {
        public TestPlanAddStepModel TestPlanAddStep;
        public bool ExisistData = false;
        public frmTestPlanExecutionAddStep(TestPlanAddStepModel testPlanAddStep)
        {
            InitializeComponent();
            TestPlanAddStep = testPlanAddStep;
            ConfigureForm();
            
        }

        private void ConfigureForm()
        {
            //lblTitle.Text += ": " + TestPlanAddStep.Title;
            //txtName.Text = TestPlanAddStep.Name;
            txtOrder.Text = (TestPlanAddStep.Order++).ToString();
            txtDescription.Focus();
            LoadCombo();
            cboConditional.SelectedIndex = -1;
            CleanConditionalControls();
            EnableConditionalDialogControls();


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
            modFunction.LoadComboConditional(cboConditional);
            modFunction.LoadComboConditionalResponse(cboConditionalResponse);

            modFunction.LoadComboInstrumentCommand(cboConditionalIFCommandTrue, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboConditionalIFCommandFalse, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboConditionalDialogCommandTrue, TestPlanAddStep.Instruments);
            modFunction.LoadComboInstrumentCommand(cboConditionalDialogCommandFalse, TestPlanAddStep.Instruments);

        }

        private void cboConditional_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (cboConditional.SelectedIndex == -1) 
                CleanConditionalControls();

            EnableConditionalDialogControls();
        }


        private void CleanConditionalControls()
        {
            cboConditionalIFCommandTrue.SelectedIndex = -1;
            cboConditionalIFCommandFalse.SelectedIndex = -1;
            cboConditionalDialogCommandTrue.SelectedIndex = -1;
            cboConditionalDialogCommandFalse.SelectedIndex = -1;
            cboConditionalResponse.SelectedIndex = -1;
            txtConditionalDialogMessageFalse.Text = "";
            txtConditionalDialogMessageTrue.Text = "";
            txtConditionalIFMessageFalse.Text = "";
            txtConditionalIFMessageTrue.Text = "";
            txtConditionalMessage.Text = "";
            chkConditionalDialogAbortFalse.Checked = false;
            chkConditionalDialogAbortTrue.Checked = false;
            chkConditionalIFAbortFalse.Checked = false;
            chkConditionalIFAbortTrue.Checked = false;
            lblConditionalResponse.Visible = false;
            lblConditionalMessage.Visible = false;


            
        }

        private void EnableConditionalDialogControls()
        {
            if (cboConditional.SelectedIndex != -1 && (int)cboConditional.SelectedValue == (int)ConditionalTestPlanEnum.Dialog)
            {
                cboConditionalResponse.Visible = true;
                txtConditionalMessage.Visible = true;
                lblConditionalResponse.Visible = true;
                lblConditionalMessage.Visible = true;

                if (tabMain.TabPages.Contains(pageIF))
                    tabMain.TabPages.Remove(pageIF);

                if (tabMain.TabPages.Contains(pageDialog))
                {
                    pageDialog.Selected = true;
                    return;
                }

                tabMain.TabPages.Add(pageDialog);
                pageDialog.Selected = true;
                return;
            }

            if (cboConditional.SelectedIndex != -1 && (int)cboConditional.SelectedValue == (int)ConditionalTestPlanEnum.IF)
            {
                cboConditionalResponse.Visible = false;
                txtConditionalMessage.Visible = false;
                lblConditionalResponse.Visible = false;
                lblConditionalMessage.Visible = false;

                if (tabMain.TabPages.Contains(pageDialog))
                    tabMain.TabPages.Remove(pageDialog);

                if (tabMain.TabPages.Contains(pageIF))
                {
                    pageIF.Selected = true;
                    return;
                }

                tabMain.TabPages.Add(pageIF);
                pageDialog.Selected = true;
                return;
            }

            tabMain.TabPages.Remove(pageDialog);
            tabMain.TabPages.Remove(pageIF);
            cboConditionalResponse.Visible = false;
            txtConditionalMessage.Visible = false;
            lblConditionalResponse.Visible = false;
            lblConditionalMessage.Visible = false;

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
            TestPlanAddStep.DialogResponse = cboConditionalResponse.SelectedIndex == -1 ? null : (ConditionalTestPlanResponseEnum)cboConditionalResponse.SelectedValue;
            TestPlanAddStep.DialogMessage = txtConditionalMessage.Text;
            GetConditionalIFData(TestPlanAddStep, commands);
            GetConditionalDialogData(TestPlanAddStep, commands);

            ExisistData = true;

            this.Dispose();
        }

        private void GetConditionalIFData(TestPlanAddStepModel TestPlanAddStep, List<InstrumentCommandBase> commands)
        {
            if (cboConditional.SelectedIndex == -1) return;

            if ((ConditionalTestPlanEnum)cboConditional.SelectedValue == ConditionalTestPlanEnum.IF)
            {
                var IdCommandTrue = cboConditionalIFCommandTrue.SelectedIndex == -1 ? Guid.Empty : new Guid(cboConditionalIFCommandTrue.SelectedValue.ToString());
                var IdCommandFalse = cboConditionalIFCommandFalse.SelectedIndex == -1 ? Guid.Empty : new Guid(cboConditionalIFCommandFalse.SelectedValue.ToString());
                var conditionalTrue = new TestPlanAddStepConditionalBase
                {
                    Message = txtConditionalIFMessageTrue.Text,
                    Command = IdCommandTrue == Guid.Empty ? null : commands.Where(x => x.Id == IdCommandTrue).FirstOrDefault(),
                    Abort = chkConditionalIFAbortTrue.Checked,
                };

                var conditionalFalse = new TestPlanAddStepConditionalBase
                {
                    Message = txtConditionalIFMessageFalse.Text,
                    Command = IdCommandFalse == Guid.Empty ? null : commands.Where(x => x.Id == IdCommandFalse).FirstOrDefault(),
                    Abort = chkConditionalIFAbortFalse.Checked,
                };

                TestPlanAddStep.DataTrue = conditionalTrue;
                TestPlanAddStep.DataFalse = conditionalFalse;
            }
        }

        private void GetConditionalDialogData(TestPlanAddStepModel TestPlanAddStep, List<InstrumentCommandBase> commands)
        {
            if (cboConditional.SelectedIndex == -1) return;

            if ((ConditionalTestPlanEnum)cboConditional.SelectedValue == ConditionalTestPlanEnum.Dialog)
            {
                var IdCommandTrue = cboConditionalDialogCommandTrue.SelectedIndex == -1 ? Guid.Empty : new Guid(cboConditionalDialogCommandTrue.SelectedValue.ToString());
                var IdCommandFalse = cboConditionalDialogCommandFalse.SelectedIndex == -1 ? Guid.Empty : new Guid(cboConditionalDialogCommandFalse.SelectedValue.ToString());
                var conditionalTrue = new TestPlanAddStepConditionalBase
                {
                    Message = txtConditionalDialogMessageTrue.Text,
                    Command = IdCommandTrue == Guid.Empty ? null : commands.Where(x => x.Id == IdCommandTrue).FirstOrDefault(),
                    Abort = chkConditionalDialogAbortTrue.Checked,
                };

                var conditionalFalse = new TestPlanAddStepConditionalBase
                {
                    Message = txtConditionalDialogMessageFalse.Text,
                    Command = IdCommandFalse == Guid.Empty ? null : commands.Where(x => x.Id == IdCommandFalse).FirstOrDefault(),
                    Abort = chkConditionalDialogAbortFalse.Checked,
                };

                TestPlanAddStep.DataTrue = conditionalTrue;
                TestPlanAddStep.DataFalse = conditionalFalse;
            }
        }
    }
}
