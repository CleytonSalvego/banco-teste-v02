using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Interface
{
    public partial class frmInterfaceCreate : Form
    {
        private readonly IInterfaceService _service;
        public frmInterfaceCreate(IInterfaceService service)
        {
            InitializeComponent();
            _service = service;
        }

        private void frmInterfaceCreate_Load(object sender, EventArgs e)
        {
            modFunction.LoadComboEnum<InputOutputEnum>(cboCommandInOutType);
            modFunction.LoadComboEnum<ModuleEnum>(cboCommandModule);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Insert();
        }

        private void Insert()
        {
            var input = new InterfaceBase
            {
                Code = txtCommandCode.Text,
                Identifier = txtCommandIdentifier.Text,
                InputOutputType = (InputOutputEnum)(cboCommandInOutType.SelectedIndex == -1 ? null : cboCommandInOutType.SelectedValue),
                Module = (ModuleEnum)(cboCommandModule.SelectedIndex == -1 ? null : cboCommandModule.SelectedValue),
                BaudRate = (decimal)txtCommandBaudRate.Value,
                Power = (decimal)txtCommandPower.Value,
                Voltage = (decimal)txtCommandVoltage.Value,
                Current = (decimal)txtCommandCurrent.Value
            };

            var result = _service.Insert(input);
            if (result == false)
            {
                MessageBox.Show("Error: Interface was not created!");
                return;
            }

            MessageBox.Show("Interface created successfully");
            ClearControls();
        }

        private void ClearControls()
        {
            txtCommandCode.Text = "";
            txtCommandIdentifier.Text = "";
            cboCommandInOutType.SelectedIndex = -1;
            cboCommandModule.SelectedIndex = -1;
            txtCommandBaudRate.Value = 0;
            txtCommandPower.Value = 0;
            txtCommandVoltage.Value = 0;
            txtCommandCurrent.Value = 0;

            txtCommandCode.Focus();
        }

        
    }
}
