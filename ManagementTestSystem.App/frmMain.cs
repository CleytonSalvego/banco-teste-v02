using ManagementTestSystem.App.Pages.Telas;
using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Service.MQTT;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManagementTestSystem.App
{
    public partial class frmMain : Form
    {
        private readonly usrPlanoTeste _usrTestPlan;
        public Point mouseLocation;

        public frmMain(usrPlanoTeste usrTestPlan)
        {
            InitializeComponent();
            _usrTestPlan = usrTestPlan;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            //frmMain.ScrollStateFullDrag = 16;
            //CreateDataDefault();
            //Carrega a tela do plano de teste

            //Descomentar para integração com MQTT Server
            try
            {
                //Conecta ao MQTT
                MQTTService.InitMQTT();
            }
            catch (Exception ex)
            {
                OpenTap.Log.Error(null, $"Erro ao tentar conectar a fila MQTT");
            }

            modFunction.AddControl(this.panelContainer, _usrTestPlan);
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            this.MinimizeBox = false;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState != FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Maximized;
                this.MaximizeBox = false;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.MaximizeBox = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDut_Click(object sender, EventArgs e)
        {
            //modFunction.AddControl(this.panelContainer, _usrDutList);
            //// _usrDutList.GenerateDutDefault();
            //_usrDutList.LoadData();
        }

        public Panel getMainPanel()
        {
            return this.panelContainer;
        }

        private void btnInstrument_Click(object sender, EventArgs e)
        {
            //modFunction.AddControl(this.panelContainer, _usrInstrumentList);
            ////_usrInstrumentList.GenerateDutDefault();
            //_usrInstrumentList.LoadData();

        }

        private void btnTestPlan_Click(object sender, EventArgs e)
        {
            modFunction.AddControl(this.panelContainer, _usrTestPlan);
        }

        private void btnInterface_Click(object sender, EventArgs e)
        {
            //modFunction.AddControl(this.panelContainer, _usrInterfaceList);
            //_usrInstrumentList.LoadData();
        }

        private void CreateDataDefault()
        {
            //_dutService.CreateDefault();
            //_interfaceService.CreateInterfacesDefault();
            //_instrumentService.CreateDefault();
            

        }

        private void testPlanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modFunction.AddControl(this.panelContainer, _usrTestPlan);
        }

        private void dutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //modFunction.AddControl(this.panelContainer, _usrDutList);
            //_usrDutList.LoadData();
        }

        private void instrumentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //modFunction.AddControl(this.panelContainer, _usrInstrumentList);
            //_usrInstrumentList.LoadData();
        }

        private void frmMain_MouseDown(object sender, MouseEventArgs e)
        {
            mouseLocation = new Point(-e.X, -e.Y);
        }

        private void frmMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseLocation.X, mouseLocation.Y);
                Location = mousePos;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            mouseLocation = new Point(-e.X, -e.Y);
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point mousePos = Control.MousePosition;
                mousePos.Offset(mouseLocation.X, mouseLocation.Y);
                Location = mousePos;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
