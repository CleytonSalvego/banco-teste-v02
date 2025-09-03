using Janus.Windows.GridEX;
using Janus.Windows.Ribbon;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using vxlapi_NET;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    public partial class usrCommandSettingsStep : UserControl
    {
        private GridEX _gridEx = new GridEX();
        private string _stepName = "";
        private string _descricao = "";
        private decimal _delay = 0;
        private Guid? _idParent = Guid.Empty;
        private string _commandName = "";
        private DynamicInstrument _instrumento;
        private decimal _order = -1;
        private decimal _orderParent = -1;
        private readonly string _variavel = "";

        public usrCommandSettingsStep(string stepName,
                                    string descricao,
                                    decimal delay,
                                    Guid? idParent,
                                    string commandName,
                                    DynamicInstrument instrumento,
                                    decimal order,
                                    decimal orderParent,
                                    string variavel,
                                    GridEX gridEx)
        {
            InitializeComponent();
            _stepName = stepName;
            _descricao = descricao;
            _delay = delay;
            _idParent = idParent;
            _commandName = commandName;
            _instrumento = instrumento;
            _order = order;
            _orderParent = orderParent;
            _variavel = variavel;
            _gridEx = gridEx;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void usrDelaySettingsStep_Load(object sender, EventArgs e)
        {
            modFunction.LoadComboEnum<XLDefine.XL_CANFD_DLC>(cboDLC);
            cboDLC.SelectedValue = Convert.ToInt16(XLDefine.XL_CANFD_DLC.DLC_CANFD_20_BYTES);

            modFunction.LoadComboEnum<TipoComandoCAN>(cboTipoComandoCAN);
            cboTipoComandoCAN.SelectedValue = Convert.ToInt16(TipoComandoCAN.Escrita);

            modFunction.LoadComboEnum<ModoLeituraEnum>(cboModo);
            cboModo.SelectedIndex = -1;

            modFunction.LoadComboEnum<PosicaoLeituraEnum>(cboPosicao);
            cboPosicao.SelectedIndex = -1;

            var comando = _instrumento?.GetCommand(_commandName);

            txtNome.Text = _stepName;
            txtDescription.Text = _descricao;
            txtDelay.Value = _delay;
            txtOrdem.Value = _order;
            cboDLC.SelectedValue = comando.DLC;
            cboTipoComandoCAN.SelectedValue = comando.TipoComandoCAN;

            if (comando.ModoLeitura == -1)
            {
                cboModo.SelectedIndex = -1;
            }
            else
            {
                cboModo.SelectedValue = comando.ModoLeitura;
            }

            if (comando.PosicaoLeitura == -1)
            {
                cboPosicao.SelectedIndex = -1;
            }
            else
            {
                cboPosicao.SelectedValue = comando.PosicaoLeitura;
            }

            txtValor.Text = comando.Valor ?? "";
            txtComando.Text = comando.Command ?? "";
            txtVariavel.Text = _variavel;

            cboConditionalParent.Enabled = _order == 1 ? false : true;
            modFunction.LoadComboStepsParentGrid(_gridEx, cboConditionalParent, _order);

            if (_orderParent != -1)
                cboConditionalParent.SelectedValue = _orderParent;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Close()
        {
            if(_order != Convert.ToDecimal(txtOrdem.Value))
            {
                txtOrdem.Tag = _order;
            }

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
