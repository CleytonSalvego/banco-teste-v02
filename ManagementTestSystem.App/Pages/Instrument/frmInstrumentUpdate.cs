using Janus.Windows.EditControls;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Instrument
{
    public partial class frmInstrumentUpdate : Form
    {
        public InstrumentModel instrumentModel = null;

        private string Id = "";
        private readonly IInstrumentService _service;
        private readonly IInterfaceService _interfaceService;
        public frmInstrumentUpdate(IInstrumentService service, IInterfaceService interfaceService = null)
        {
            _service = service;
            _interfaceService = interfaceService;
            InitializeComponent();
            ConfigureUserControl();

        }

        private void frmInstrumentCreate_Load(object sender, EventArgs e)
        {
            ConfigureUserControl();

            if (instrumentModel != null )
            {
                txtName.Text = instrumentModel.Instrument.Name;
                txtIdentifier.Text = instrumentModel.Instrument.Identifier;
                txtDescription.Text = instrumentModel.Instrument.Description;
                cboProtocol.SelectedValue = instrumentModel.Instrument.Protocol;
                txtAddress.Text = instrumentModel.Instrument.Address;
                txtIOTimeout.Value = instrumentModel.Instrument.IOTimeout;
                txtLockHoldOff.Value = instrumentModel.Instrument.LockHoldOff;
                txtRetries.Value = instrumentModel.Instrument.Retries;
                chkLockQueries.Checked = instrumentModel.Instrument.LockQueries;
                chkLockInstrument.Checked = instrumentModel.Instrument.LockInstrument;
            }
        }

        private void ConfigureUserControl()
        {
            txtName.Focus();
            modFunction.LoadComboEnum<ProtocolEnum>(cboProtocol);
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
            if(instrumentModel == null)
            {
                Insert();
                return;
            }

            instrumentModel.Instrument.Name = txtName.Text;
            instrumentModel.Instrument.Identifier = txtIdentifier.Text;
            instrumentModel.Instrument.Description = txtDescription.Text;
            instrumentModel.Instrument.Protocol = (ProtocolEnum)(cboProtocol.SelectedIndex == -1 ? 0 : cboProtocol.SelectedValue);
            instrumentModel.Instrument.Address = txtAddress.Text;
            instrumentModel.Instrument.IOTimeout = (decimal)txtIOTimeout.Value;
            instrumentModel.Instrument.LockHoldOff = (decimal)txtLockHoldOff.Value;
            instrumentModel.Instrument.Retries = (decimal)txtRetries.Value;
            instrumentModel.Instrument.LockQueries = chkLockQueries.Checked;
            instrumentModel.Instrument.LockInstrument = chkLockInstrument.Checked;

            this.Dispose();
        }


        private void Insert()
        {

            if (Id != "") return;

            var input = new InstrumentBase
            {
                Name = txtName.Text,
                Identifier = txtIdentifier.Text,
                Description = txtDescription.Text,
                Protocol = (ProtocolEnum)(cboProtocol.SelectedIndex == -1 ? 0 : cboProtocol.SelectedValue),
                Address = txtAddress.Text,
                IOTimeout = (decimal)txtIOTimeout.Value,
                LockHoldOff = (decimal)txtLockHoldOff.Value,
                Retries = (decimal)txtRetries.Value,
                LockQueries = chkLockQueries.Checked,
                LockInstrument = chkLockInstrument.Checked
        };

            //var result = _service.Insert(input);
            //if (result == false) Id = "";

            Id = input.Id.ToString();

        }

       

        public InterfaceBase GetInterface(UIComboBox comboBox)
        {
            if (comboBox.SelectedIndex == -1) return null;

            var interfaceId = comboBox.SelectedValue;

            return _interfaceService.GetById((Guid)interfaceId);
        }

       

        private void ClearControls()
        {
            txtName.Text = "";
            txtIdentifier.Text = "";
            txtDescription.Text = "";
            cboProtocol.SelectedIndex = -1;
            txtAddress.Text = "";
            txtIOTimeout.Value = 0;
            txtLockHoldOff.Value = 0;
            txtRetries.Value = 0;
            chkLockQueries.Checked = false;
            chkLockInstrument.Checked = false;
            txtName.Focus();
        }

       
    }
}
