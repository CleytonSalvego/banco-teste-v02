using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    public partial class usrDialogSettingsStep : UserControl
    {
        private GridEX _gridEx = new GridEX();
        private string _name = "";
        private decimal _delay = 0;
        private decimal _timeout = 0;
        private string _title = "";
        private string _message = "";
        private IfYesOkEnum? _ifYesNoEnum;
        private IfNoCancelEnum? _ifNoCancelEnum;
        private ConditionalTestPlanResponseEnum? _conditionalTestPlanResponseEnum;
        private decimal _order = -1;
        private decimal _orderParent = -1;

        private Guid _idParent = Guid.Empty;
        private List<InstrumentModel> _listInstruments = new List<InstrumentModel>();
        public usrDialogSettingsStep(string name,
                                     decimal delay,
                                     decimal timeout,
                                     string title,
                                     string message,
                                     Guid idParent,
                                     IfYesOkEnum? ifYesOkEnum,
                                     IfNoCancelEnum? ifNoCancelEnum,
                                     ConditionalTestPlanResponseEnum? conditionalTestPlanResponseEnum,
                                     GridEX gridEx,
                                     decimal order,
                                     decimal orderParent)
        {
            InitializeComponent();
            _name = name;
            _delay = delay;
            _timeout = timeout;
            _idParent = idParent;
            _title = title;
            _message = message;
            _ifYesNoEnum = ifYesOkEnum;
            _ifNoCancelEnum = ifNoCancelEnum;
            _conditionalTestPlanResponseEnum = conditionalTestPlanResponseEnum;
            _gridEx = gridEx;
            _order = order;
            _orderParent = orderParent;
        }

        private void usrDelaySettingsStep_Load(object sender, EventArgs e)
        {
            cboConditionalParent.Enabled = _order == 1 ? false : true;
            modFunction.LoadComboStepsParentGrid(_gridEx, cboConditionalParent, _order);
            modFunction.LoadComboEnum<IfYesOkEnum>(cboIfYesOk);
            modFunction.LoadComboEnum<IfNoCancelEnum>(cboIfNoCancel);
            modFunction.LoadComboEnum<ConditionalTestPlanResponseEnum>(cboButtonType);

            txtName.Text = _name;
            txtDelay.Value = _delay;
            txtTimeout.Value = _timeout;
            if (_orderParent != -1)
                cboConditionalParent.SelectedValue = _orderParent;

            txtTitle.Text = _title;
            txtMessage.Text = _message;
            cboIfYesOk.SelectedValue = _ifYesNoEnum;
            cboIfNoCancel.SelectedValue = _ifNoCancelEnum;
            cboButtonType.SelectedValue = _conditionalTestPlanResponseEnum;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Close()
        {
            var parent = this.ParentForm;
            if (parent == null || parent.GetType() != typeof(frmMain))
                return;

            Control.ControlCollection controls = parent.Controls;

            foreach (Control usrControl in controls)
            {
                if (usrControl.Name != "panelContainer") continue;

                Control.ControlCollection controlItens = usrControl.Controls;

                foreach (Control inputControls in controlItens)
                {

                    if (inputControls.Name != "usrTestPlan") continue;

                    Control.ControlCollection controlItensUsrPlanTest = inputControls.Controls;

                    foreach (Control inputControlsUsrPlanTest in controlItensUsrPlanTest)
                    {
                        Console.WriteLine(inputControlsUsrPlanTest.Name);

                        if (inputControlsUsrPlanTest.Name != "panelSettingStep") continue;

                        Panel panelSettings = (Panel)inputControlsUsrPlanTest;

                        panelSettings.Visible = false;

                    }
                }

            }
        }
    }
}
