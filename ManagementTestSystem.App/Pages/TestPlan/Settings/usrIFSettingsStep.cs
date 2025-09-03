using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Domain.Models.TestPlan;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    public partial class usrIFSettingsStep : UserControl
    {
        private GridEX _gridEx = new GridEX();
        
        private string _description = "";
        private decimal _delay = 0;
        private decimal? _idEtapaComparador = -1;
        private int? _idCondicional = -1;
        private string _resultadoEsperado = "";
        private int? _verdadeiro = -1;
        private int? _falso = -1;
        private decimal _order = -1;

        public usrIFSettingsStep(string description,
                                 decimal delay,
                                 decimal? idEtapaComparador,
                                 GridEX gridEx,
                                 decimal order,
                                 int? idCondicional = -1,
                                 string resultadoEsperado = "",
                                 int? verdadeiro = -1,
                                 int? falso = -1)
        {
            InitializeComponent();
            _description = description;
            _delay = delay;
            _idEtapaComparador = idEtapaComparador;
            _gridEx = gridEx;
            _order = order;
            _idCondicional = idCondicional;
            _resultadoEsperado = resultadoEsperado;
            _verdadeiro = verdadeiro;
            _falso = falso;
        }

        private void btnSave_Click(object sender, EventArgs e)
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

                    if (inputControls.Name != "usrPlanoTeste") continue;

                    Control.ControlCollection controlItensUsrPlanTest = inputControls.Controls;

                    foreach (Control inputControlsUsrPlanTest in controlItensUsrPlanTest)
                    {

                        if (inputControlsUsrPlanTest.Name != "panelSettingStep") continue;

                        Panel panelSettings = (Panel)inputControlsUsrPlanTest;

                        panelSettings.Visible = false;

                    }
                }

            }
        }

        private void usrDelaySettingsStep_Load(object sender, EventArgs e)
        {
            modFunction.LoadComboStepsGrid(_gridEx, cboEtapaComparador, _order);
            modFunction.LoadComboEnum<OperacaoCondicional>(cboConditionalIF);
            modFunction.LoadComboEnum<ConditionalEqualsEnum>(cboConditionalTrue);
            modFunction.LoadComboEnum<ConditionalEqualsEnum>(cboConditionalFalse);
            txtDescription.Text = _description;
            txtDelay.Value = _delay;
            txtResultadoEsperado.Text = _resultadoEsperado;
            
            if (_idEtapaComparador != null || _idEtapaComparador > -1)
                cboEtapaComparador.SelectedValue = _idEtapaComparador;

            if (_idCondicional != null || _idCondicional > -1)
                cboConditionalIF.SelectedValue = _idCondicional;

            if (_verdadeiro != null || _verdadeiro > -1)
                cboConditionalTrue.SelectedValue = _verdadeiro;

            if (_falso != null || _falso > -1)
                cboConditionalFalse.SelectedValue = _falso;
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            //if (!validateConditional()) return;

            //if (_conditionalsIF == null)
            //    _conditionalsIF = new List<TestPlanAddStepSettingsConditionalIFModel>();

            //var conditional = new TestPlanAddStepSettingsConditionalIFModel();
            //conditional.ConditionalIF = cboConditionalIF.SelectedIndex == -1 ? -1 : (decimal)cboConditionalIF.SelectedValue;
            //conditional.Equals = cboConditionalEquals.SelectedIndex == -1 ? ConditionalEqualsEnum.Pass : (ConditionalEqualsEnum)cboConditionalEquals.SelectedValue;
            //conditional.Then = cboConditionalThen.SelectedIndex == -1 ? ConditionalThenEnum.RunChildren : (ConditionalThenEnum)cboConditionalThen.SelectedValue;
            //conditional.Description = $"IF: {cboConditionalIF.Text} - Equals: {modExtension.GetEnumDescription((ConditionalEqualsEnum)cboConditionalEquals.SelectedValue)} - Then: {modExtension.GetEnumDescription((ConditionalThenEnum)cboConditionalThen.SelectedValue)}";
            //_conditionalsIF.Add(conditional);
            //trvConditionals.Nodes.Add(conditional.Id.ToString(), conditional.Description);
            //trvConditionals.Refresh();
            //trvConditionals.ExpandAll();
        }

        private bool validateConditional()
        {
            var result = true;

            if (cboConditionalIF.SelectedIndex == -1) result = false;
            if (cboConditionalTrue.SelectedIndex == -1) result = false;
            if (cboConditionalFalse.SelectedIndex == -1) result = false;

            return result;
        }

        private void trvConditionals_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
