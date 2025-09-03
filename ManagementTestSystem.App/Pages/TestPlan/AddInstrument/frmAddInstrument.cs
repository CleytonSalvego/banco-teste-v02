using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Domain.Models.Instrument;
using ManagementTestSystem.Service.Dut;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.AddInstrument
{
    public partial class frmAddInstrument : Form
    {
        private readonly IInstrumentService _instrumentService;
        private readonly IVisaManager _visaManager;

        TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
        List<InstrumentBase> instrumentList = new List<InstrumentBase>();
        public List<InstrumentModel> testPlanInstrumentList = new List<InstrumentModel>();
        public List<InstrumentBase> itemSelectedList = new List<InstrumentBase>();
        TreeNodeMouseClickEventArgs? nodeSelected;

        public frmAddInstrument(IInstrumentService instrumentService, IVisaManager visaManager)
        {
            InitializeComponent();
            _instrumentService = instrumentService;
            _visaManager = visaManager;
        }

        private void AddInstrument_Load(object sender, EventArgs e)
        {
            trvInstrument.Nodes.Clear();
            trvInstrument.CheckBoxes = false;
            //instrumentList = LoadData();
            //modFunction.LoadComboList(cboInstrument, LoadData());

            //var devicesConnected = _visaManager.GetInstrumentsList();

            var devicesConnected = _visaManager.FindResources();

            if (devicesConnected.Any())
                modFunction.LoadComboDevicesConnectedVisa(cboDevicesConnected, devicesConnected);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            itemSelectedList.Clear();
            this.Dispose();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            itemSelectedList.Clear();
            this.Dispose();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var validateItemTestPlan = testPlanInstrumentList.Where(x => x.Instrument.Identifier.ToLower() == txtIdentifier.Text.ToLower() &&
                                                                         x.Instrument.Name.ToLower() == txtName.Text.ToLower()).ToList();
            if (validateItemTestPlan.Any())
            {
                MessageBox.Show("This item already exists on TestPlan list", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboInstrument.Focus();
                return;
            }

            var validateItemDutSelectedItem = itemSelectedList.Where(x => x.Identifier.ToLower() == txtIdentifier.Text.ToLower() &&
                                                                          x.Name.ToLower() == txtName.Text.ToLower()).ToList();
            if (validateItemDutSelectedItem.Any())
            {
                MessageBox.Show("This item already exists on selected list", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboInstrument.Focus();
                return;
            }


            var item = instrumentList.Where(x => x.Id == new Guid(txtIdentifier.Tag.ToString())).FirstOrDefault();
            if (item == null) return;

            var instrument = new InstrumentBase
            {
                Id = item.Id,
                Name = textInfo.ToTitleCase(txtName.Text.ToLower()),
                Identifier = txtIdentifier.Text,
                Description = item.Description,
                Protocol = item.Protocol,
                Interface = item.Interface,
                DeviceConnected = cboDevicesConnected.SelectedIndex == -1 ? null : cboDevicesConnected.Text
            };

            itemSelectedList.Add(instrument);

            cboInstrument.Focus();
            trvInstrument.Nodes.Add(instrument.Id.ToString(), $"{instrument.Identifier} - {instrument.Name}");
            trvInstrument.Refresh();
            trvInstrument.ExpandAll();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cboInstrument_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboInstrument.SelectedIndex == -1)
            {
                txtIdentifier.Text = "";
                txtName.Text = "";
                return;
            }

            txtIdentifier.Text = textInfo.ToTitleCase(cboInstrument.Text.ToLower()); 
            txtIdentifier.Tag = cboInstrument.SelectedValue;
            txtName.Text = textInfo.ToTitleCase(cboInstrument.Text.ToLower());
        }

        public List<DynamicInstrument> LoadData()
        {
            return _instrumentService.GetAll();
        }

        private void trvInstrument_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Would you like to delete checked itens?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                modFunction.RemoveCheckedNodes(trvInstrument.Nodes, itemSelectedList);

        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Would you like to delete item?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                modFunction.RemoveNode(trvInstrument.Nodes, trvInstrument.SelectedNode, itemSelectedList);
        }
    }
}
