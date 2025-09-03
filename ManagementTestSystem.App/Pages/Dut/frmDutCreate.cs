using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Models.DUT;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Dut
{
    public partial class frmDutCreate : Form
    {

        public DutBase dutModel = null;

        private readonly IDutService _service;
        public frmDutCreate(IDutService service)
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
            dutModel.Interface = txtInterface.Text;
            this.Dispose();
        }

        private void Insert()
        {
            var input = new DutBase
            {
                Name = txtName.Text,
                Identifier = txtIdentifier.Text,
                Protocol = (ProtocolEnum)(cboProtocol.SelectedIndex == -1 ? 0 : cboProtocol.SelectedValue),
                Interface = txtInterface.Text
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
            txtInterface.Text = "";
            cboProtocol.SelectedIndex = -1;

            txtName.Focus();
        }

        private void frmDutCreate_Load(object sender, EventArgs e)
        {
            if (dutModel == null) return;

            txtName.Text = dutModel.Name;
            txtIdentifier.Text = dutModel.Identifier;
            txtInterface.Text = dutModel.Interface;
            cboProtocol.SelectedValue = dutModel.Protocol;

            txtName.Focus();

        }
    }
}
