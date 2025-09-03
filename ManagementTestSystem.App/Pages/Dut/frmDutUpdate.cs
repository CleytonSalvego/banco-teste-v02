using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Dut
{
    public partial class frmDutUpdate : Form
    {

        public DutBase dutModel = null;

        private readonly IDutService _service;
        public frmDutUpdate(IDutService service)
        {
            _service = service;
            InitializeComponent();
            ConfigureUserControl();
        
        }

        private void ConfigureUserControl()
        {
            txtName.Focus();
            cboProtocol.Items.Clear();
            cboProtocol.Items.Add("Private", 0);
            cboProtocol.Items.Add("SCPI", 1);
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
            if (dutModel == null)
            {
                Insert();
                return;
            }

            dutModel.Name = txtName.Text;
            dutModel.Identifier = txtIdentifier.Text;
            dutModel.Protocol = (ProtocolEnum)(cboProtocol.SelectedIndex == -1 ? 0 : cboProtocol.SelectedValue);
            dutModel.Address = txtAddress.Text;
            dutModel.IOTimeout = (decimal)txtIOTimeout.Value;
            dutModel.LockHoldOff = (decimal)txtLockHoldOff.Value;
            dutModel.Retries = (decimal)txtRetries.Value;
            dutModel.LockQueries = chkLockQueries.Checked;
            dutModel.LockInstrument = chkLockInstrument.Checked;
            this.Dispose();
        }

        private void Insert()
        {
            var input = new DutBase
            {
                Name = txtName.Text,
                Identifier = txtIdentifier.Text,
                Protocol = (ProtocolEnum)(cboProtocol.SelectedIndex == -1 ? 0 : cboProtocol.SelectedValue),
                Address = txtAddress.Text,
                IOTimeout = (decimal)txtIOTimeout.Value,
                LockHoldOff = (decimal)txtLockHoldOff.Value,
                Retries = (decimal)txtRetries.Value,
                LockQueries = chkLockQueries.Checked,
                LockInstrument = chkLockInstrument.Checked
        };

            var result = _service.Insert(input);
            if (result == false)
            {
                MessageBox.Show("Error: Dut was not created!");
                return;
            }

            MessageBox.Show("Dut created successfully");
            ClearControls();
        }

        private void ClearControls()
        {
            txtName.Text = "";
            txtIdentifier.Text = "";
            cboProtocol.SelectedIndex = -1;
            txtAddress.Text = "";
            txtIOTimeout.Value = 0;
            txtLockHoldOff.Value = 0;
            txtRetries.Value = 0;
            chkLockQueries.Checked = false;
            chkLockInstrument.Checked = false;

            txtName.Focus();
        }

        private void frmDutCreate_Load(object sender, EventArgs e)
        {
            if (dutModel == null) return;

            txtName.Text = dutModel.Name;
            txtIdentifier.Text = dutModel.Identifier;
            cboProtocol.SelectedValue = dutModel.Protocol;
            txtAddress.Text = dutModel.Address;
            txtIOTimeout.Value = dutModel.IOTimeout;
            txtLockHoldOff.Value = dutModel.LockHoldOff;
            txtRetries.Value = dutModel.Retries;
            chkLockQueries.Checked = dutModel.LockQueries;
            chkLockInstrument.Checked = dutModel.LockInstrument;

            txtName.Focus();

        }
    }
}
