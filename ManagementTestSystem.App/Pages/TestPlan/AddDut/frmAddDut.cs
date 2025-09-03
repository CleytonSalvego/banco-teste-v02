using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.AddDut
{
    public partial class frmAddDut : Form
    {
        private readonly IDutService _dutService;

        TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
        List<DutBase> dutList = new List<DutBase>();
        public ImageList imageList = new ImageList();
        public List<DutBase> testPlanDutList = new List<DutBase>();
        public List<DutBase> itemSelectedList = new List<DutBase>();
        public frmAddDut(IDutService dutService)
        {
            InitializeComponent();
            _dutService = dutService;
        }

        private void frmAddDut_Load(object sender, EventArgs e) 
        {
            trvDUT.Nodes.Clear();
            trvDUT.CheckBoxes = false;
            dutList = LoadDuts();
            modFunction.LoadComboList(cboDUT, LoadDuts());

        }

        public List<DutBase> LoadDuts()
        {
            return _dutService.GetAll();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void trvDUT_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            grpSettings.Enabled = true;
        }

        private void cboDUT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDUT.SelectedIndex == -1)
            {
                txtIdentifier.Text = "";
                txtName.Text = "";
                return;
            }

            txtIdentifier.Text = textInfo.ToTitleCase(cboDUT.Text.ToLower());
            txtIdentifier.Tag = cboDUT.SelectedValue;
            txtName.Text = textInfo.ToTitleCase(cboDUT.Text.ToLower());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var validateItemTestPlan = testPlanDutList.Where(x => x.Identifier.ToLower() == txtIdentifier.Text.ToLower() && 
                                                                  x.Name.ToLower() == txtName.Text.ToLower()).ToList();
            if (validateItemTestPlan.Any())
            {
                MessageBox.Show("This item already exists on TestPlan list", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentifier.Focus();
                return;
            }

            var validateItemDutSelectedItem = itemSelectedList.Where(x => x.Identifier.ToLower() == txtIdentifier.Text.ToLower() && 
                                                                          x.Name.ToLower() == txtName.Text.ToLower()).ToList();
            if (validateItemDutSelectedItem.Any())
            {
                MessageBox.Show("This item already exists on selected list", "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentifier.Focus();
                return;
            }


            var item = dutList.Where(x => x.Id == new Guid(txtIdentifier.Tag.ToString())).FirstOrDefault();
            if (item == null) return;

            var dut = new DutBase
            {
                Id = item.Id,
                Name = textInfo.ToTitleCase(txtName.Text.ToLower()),
                Identifier = txtIdentifier.Text,
                Protocol = item.Protocol,
                Interface = item.Interface
            };
            
            itemSelectedList.Add(dut);
            txtIdentifier.Focus();

            trvDUT.Nodes.Add(dut.Id.ToString(), $"{dut.Identifier} - {dut.Name}");
            trvDUT.ExpandAll();
        }

        private void trvDUT_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Would you like to delete checked itens?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                modFunction.RemoveCheckedNodes(trvDUT.Nodes, itemSelectedList);

            
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Would you like to delete item?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                modFunction.RemoveNode(trvDUT.Nodes, trvDUT.SelectedNode, itemSelectedList);
        }
    }
}
