using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Interface
{
    public partial class usrInterfaceList : UserControl
    {
        private readonly IInterfaceService _service;
        public usrInterfaceList(IInterfaceService service)
        {
            InitializeComponent();
            _service = service;
            LoadData();
        }

        private void usrInterfaceList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            var parent = this.ParentForm;
            if (parent == null || parent.GetType() != typeof(frmMain))
                return;

            Panel panelContainer = (parent as frmMain).Controls["panelContainer"] as Panel;

            modFunction.RemoveControl(panelContainer, this);
        }

        private void btnNew_Click(object sender, System.EventArgs e)
        {
            var frmCreate = new frmInterfaceCreate(_service);
            frmCreate.ShowDialog();
            LoadData();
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
                modFunction.FormatGridInterfaceList(grdList);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }


        }

       
    }
}
