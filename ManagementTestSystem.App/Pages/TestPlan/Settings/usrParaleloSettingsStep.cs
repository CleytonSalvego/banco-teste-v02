using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    public partial class usrParaleloSettingsStep : UserControl
    {
        private GridEX _gridEx = new GridEX();
        private string _stepname = "";
        private string _description = "";
        private decimal _delay = 0;
        private Guid _idParent = Guid.Empty;
        //private List<InstrumentModel> _listInstruments = new List<InstrumentModel>();
        private decimal _order = -1;
        private decimal _orderParent = -1;
        public usrParaleloSettingsStep(string stepName, 
                                       string description,
                                       decimal delay,
                                       Guid idParent,
                                       //List<InstrumentModel> listInstruments,
                                       GridEX gridEx,
                                       decimal order,
                                       decimal orderParent = -1)
        {
            InitializeComponent();
            _stepname = stepName; 
            _description = description;
            _delay = delay;
            _idParent = idParent;
            //_listInstruments = listInstruments;
            _gridEx = gridEx;
            _order = order;
            _orderParent = orderParent;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void usrParaleloSettingsStep_Load(object sender, EventArgs e)
        {
            cboConditionalParent.Enabled = _order == 1 ? false : true;
            modFunction.LoadComboStepsParentGrid(_gridEx,cboConditionalParent, _order);
            txtNome.Text = _stepname; 
            txtDescription.Text = _description;
            txtDelay.Value = _delay;
            if (_orderParent != -1)
                cboConditionalParent.SelectedValue = _orderParent;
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

                    //if (inputControls.Name != "usrTestPlan") continue;
                    if (inputControls.Name != "usrPlanoTeste") continue;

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
