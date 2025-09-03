using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Windows.Forms;


namespace ManagementTestSystem.App.Pages.Dut
{
    public partial class usrDutList : UserControl
    {
        private readonly IDutService _service;

        public usrDutList(IDutService service)
        {
            _service = service;
            InitializeComponent();
            ConfigureUserControl();
            
        }

        private void ConfigureUserControl()
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var parent = this.ParentForm;
            if (parent == null || parent.GetType() != typeof(frmMain))
                return;

            Panel panelContainer = (parent as frmMain).Controls["panelContainer"] as Panel;

            modFunction.RemoveControl(panelContainer, this);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            var frmDutCreate = new frmDutCreate(_service);
            frmDutCreate.ShowDialog();
            LoadData();
        }

        public void GenerateDutDefault()
        {
            _service.CreateDefault();
        }

        public void LoadData()
        {
            try
            {
                var data = _service.GetAll();
                grdList.DataSource = null;
                grdList.DataSource = data;
                grdList.DataMember = "Table1";
                grdList.RetrieveStructure();

                modFunction.FormatGridDutList(grdList);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
            

        }

    }
}
