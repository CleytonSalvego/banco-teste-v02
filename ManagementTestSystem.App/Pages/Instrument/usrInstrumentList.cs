using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Interfaces.Services;
using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.Web.Routing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace ManagementTestSystem.App.Pages.Instrument
{
    public partial class usrInstrumentList : UserControl
    {
        private readonly IInstrumentService _service;
        private readonly IInterfaceService _interfaceService;
        

        public usrInstrumentList(IInstrumentService service, IInterfaceService interfaceService)
        {
            _service = service;
            InitializeComponent();
            ConfigureUserControl();
            _interfaceService = interfaceService;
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
            var frmCreate = new frmInstrumentCreate(_service, _interfaceService);
            frmCreate.ShowDialog();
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
                grdList.DataSource = data;
                grdList.DataMember = "Table1";
                grdList.RetrieveStructure();

                modFunction.FormatGridInstrumentList(grdList);


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }

        int lastId = 0;
        private int AddMessage(string subject, string from, DateTime date, object parentId)
        {
            return 1;
            //lastId++;
            //data.Rows.Add(lastId, subject, from, date, parentId);
            //return lastId;
        }

        private void createDataTable()
        {
            var data = _service.GetAll();
            //DataSet dataSet = new DataSet();
            DataTable dataTableMain = new DataTable("Table1");
            dataTableMain.Columns.Add("Id", typeof(string));
            //dataTableMain.Columns.Add("Name", typeof(string));
            //dataTableMain.Columns.Add("Identifier", typeof(string));
            //dataTableMain.Columns.Add("Protocol", typeof(string));
            //dataTableMain.Columns.Add("Interface", typeof(string));
            //dataTableMain.Columns.Add("CreatedAt", typeof(DateTime));
            //dataTableMain.Columns.Add("UpdatedAt", typeof(DateTime));

            DataTable dataTableChild = new DataTable("Item");
            dataTableChild.Columns.Add("Id", typeof(int));
            dataTableChild.Columns.Add("IdInstrument", typeof(string));
            //dataTableChild.Columns.Add("Description", typeof(string));
            //dataTableChild.Columns.Add("Interface", typeof(string));

            foreach (var item in data)
            {
                dataTableMain.Rows.Add(item.Id);

                for (int i = 0; i <= 3; i++)
                {
                    dataTableChild.Rows.Add(i, item.Id);
                }
            }


            //foreach (var item in data)
            //{
            //    dataTableMain.Rows.Add(item.Id, item.Name, item.Identifier, item.Protocol, item.Interface, item.CreatedAt, item.UpdatedAt);

            //    for (int i = 0; i <= 3; i++)
            //    {
            //        dataTableChild.Rows.Add(i, item.Id, $"Code-{i}", $"Teste-0{i}");
            //    }
            //}

            //dataSet.Tables.Add(dataTableMain);
            //dataSet.Tables.Add(dataTableChild);
            //dataSet.Relations.Add(dataSet.Tables[1].TableName, dataSet.Tables[0].Columns["Id"], dataSet.Tables[1].Columns["IdInstrument"]);
            //grdList.DataSource = dataSet;
            //grdList.DataMember = "Table1";
            //grdList.Hierarchical = true;
            //grdList.RootTable.HierarchicalMode = HierarchicalMode.UseChildTables;
            //grdList.RetrieveStructure();
            //grdList.Hierarchical = true;
            //grdList.RootTable.HierarchicalMode = HierarchicalMode.UseChildTables;
            //grdList.Refresh();
            ////////Specify the Parent and child fields
            ////grdList.RootTable.SelfReferencingSettings.ParentDataMember = "Id";
            ////grdList.RootTable.SelfReferencingSettings.ChildDataMember = "IdInstrument";


            ////modFunction.FormatGrid(grdList, "Id", false);

            ////grdList.DataSource = null;
            ////grdList.DataSource = data;
            ////grdList.DataMember = "Table1";
            ////grdList.RetrieveStructure();

            ////modFunction.FormatGrid(grdList, "Id", false);



            DataTable paisTable = dataTableMain;
            DataTable filhosTable = dataTableChild;

            if (paisTable.Rows.Count == 0 || filhosTable.Rows.Count == 0)
            {
                MessageBox.Show("As tabelas de dados estão vazias.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar se há colunas de chave nas tabelas
            if (!paisTable.Columns.Contains("Id") || !filhosTable.Columns.Contains("IdInstrument"))
            {
                MessageBox.Show("As tabelas de dados não contêm as colunas de chave necessárias.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Relacione as duas DataTables usando uma chave estrangeira
            DataColumn paiColumn = paisTable.Columns["Id"];
            DataColumn filhoColumn = filhosTable.Columns["IdInstrument"];

            DataSet dataSet = new DataSet();
            dataSet.Tables.Add(paisTable);
            dataSet.Tables.Add(filhosTable);
            DataRelation relation = new DataRelation("PaisFilhosRelation", paiColumn, filhoColumn);
            dataSet.Relations.Add(relation);

            // Configurar a estrutura da grid
            grdList.RootTable.Columns.Clear();
            grdList.RootTable.Caption = "Table1";
            grdList.RootTable.ChildTables.Clear();

            // Adicionar colunas da DataTable dos pais à grid
            foreach (DataColumn column in paisTable.Columns)
            {
                grdList.RootTable.Columns.Add(column.ColumnName, ColumnType.Text);
            }

            // Adicionar colunas da DataTable dos filhos como ChildTable da grid
            GridEXTable childTable = new GridEXTable();
            childTable.Caption = "Item";
            foreach (DataColumn column in filhosTable.Columns)
            {
                childTable.Columns.Add(column.ColumnName, ColumnType.Text);
            }
            grdList.RootTable.ChildTables.Add(childTable);

            // Vincular o DataSet à grid
            //grdList.SetDataBinding(dataSet, paisTable.TableName);

            grdList.DataSource = dataSet;
            grdList.DataMember = paisTable.TableName;

            // Auto-resize das colunas para ajustar o conteúdo
            grdList.AutoSizeColumns();
            grdList.Refresh();
        }

    }
}
