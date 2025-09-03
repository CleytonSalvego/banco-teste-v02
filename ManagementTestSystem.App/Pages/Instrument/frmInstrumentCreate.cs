using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Diagnostics.Metrics;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Instrument
{
    public partial class frmInstrumentCreate : Form
    {
        public InstrumentModel instrumentModel = null;

        private string Id = "";
        private readonly IInstrumentService _service;
        private readonly IInterfaceService _interfaceService;
        public frmInstrumentCreate(IInstrumentService service, IInterfaceService interfaceService = null)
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
                cboInterface.SelectedValue = instrumentModel.Instrument.Interface;
            }
        }

        private void ConfigureUserControl()
        {
            txtName.Focus();
            modFunction.LoadComboEnum<ProtocolEnum>(cboProtocol);
            modFunction.LoadComboEnum<InterfaceEnum>(cboInterface);
            modFunction.LoadComboComunicationInterface(cboCommandInterface);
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
            instrumentModel.Instrument.Interface = (InterfaceEnum)(cboInterface.SelectedIndex == -1 ? 0 : cboInterface.SelectedValue);

            this.Dispose();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            InsertCommand();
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
                Interface = (InterfaceEnum)(cboInterface.SelectedIndex == -1 ? 0 : cboInterface.SelectedValue),
            };

            //var result = _service.Insert(input);
            //if (result == false) Id = "";

            Id = input.Id.ToString();

        }

        private void InsertCommand()
        {

            var input = new InstrumentCommandBase
            {
                Description = txtCommandDescription.Text,
                Interface = GetInterface(cboCommandInterface),
                Command = txtCommandCommand.Text,
            };

            Insert();

            if (Id == "") return;
            input.IdInstrument = new Guid(Id);
            var result = _service.InsertCommand(input);
            if (result == false) return;

            LoadDataCommand(input.IdInstrument);


            ClearCommandControls();
        }

        public InterfaceBase GetInterface(UIComboBox comboBox)
        {
            if (comboBox.SelectedIndex == -1) return null;

            var interfaceId = comboBox.SelectedValue;

            return _interfaceService.GetById((Guid)interfaceId);
        }

        public void LoadDataCommand(Guid? IdInstrument)
        {
            try
            {
                var data = _service.GetCommandGrid((Guid)IdInstrument);
                //grdCommand.DataSource = null;
                grdCommand.DataSource = data.ToDataSet();
                grdCommand.ColumnAutoResize = true;
                grdCommand.AllowEdit = InheritableBoolean.False;
                grdCommand.RetrieveStructure();
                modFunction.FormatGridInstrumentCommandCreate(grdCommand);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }


        }

        private void ClearControls()
        {
            txtName.Text = "";
            txtIdentifier.Text = "";
            txtDescription.Text = "";
            cboProtocol.SelectedIndex = -1;
            cboInterface.SelectedIndex = -1;
            txtName.Focus();
        }

        private void ClearCommandControls()
        {
            txtCommandDescription.Text = "";
            txtCommandCommand.Text = "";
            cboCommandInterface.SelectedIndex = -1;
        }

       
    }
}
