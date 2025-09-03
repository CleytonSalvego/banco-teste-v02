using Janus.Windows.GridEX;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Service.PlanoTeste;
using System;
using System.Globalization;
using System.Linq;
using System.Timers;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Telas
{
    public partial class frmHistorico : Form
    {
        TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;
        public string PlanoTesteName { get; set; }

        private System.Timers.Timer _timer;

        public frmHistorico()
        {
            InitializeComponent();
        }

        private void frmHistorico_Load(object sender, EventArgs e)
        {
            IniciarTimer();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (_timer != null && _timer.Enabled)
                _timer.Stop();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_timer != null && _timer.Enabled)
                _timer.Stop();
            this.Close();
        }

        private void IniciarTimer()
        {
            _timer = new System.Timers.Timer(1500); 
            _timer.Elapsed += LoadData;
            _timer.AutoReset = true;
            _timer.Start();
        }

        public void LoadData(object sender, ElapsedEventArgs e)
        {
            var data = TestPlantExecutionService.GetHistoric(PlanoTesteName);

            // Atualiza o grid dentro do thread da UI
            if (this.InvokeRequired)
            {
                this.BeginInvoke((MethodInvoker)(() => AtualizarGrid(data)));
            }
            else
            {
                AtualizarGrid(data);
            }

        }

        private void AtualizarGrid(object data)
        {
            var list = data as System.Collections.IEnumerable;

            if (list != null && list.Cast<object>().Any())
            {
                grdList.DataSource = list;
                grdList.ColumnAutoResize = true;
                grdList.AllowEdit = InheritableBoolean.False;
                grdList.RetrieveStructure();
                grdList.SelectionMode = Janus.Windows.GridEX.SelectionMode.SingleSelection;
                grdList.DynamicFiltering = true;
                modFunction.FormatGridTestPlanExecutionHistorico(grdList);
            }
            else
            {
                MessageBox.Show("Nenhum histórico encontrado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Dispose();
            }
        }

        private void frmHistorico_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_timer != null && _timer.Enabled)
                _timer.Stop();
            this.Dispose();
        }
    }
}
