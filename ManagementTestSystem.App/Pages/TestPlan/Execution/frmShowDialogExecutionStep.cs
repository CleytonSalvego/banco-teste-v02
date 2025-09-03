using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.TestPlan.Execution
{
    public partial class frmShowDialogExecutionStep : Form
    {
        public string Title = "";
        public string Message = "";
        public bool Result = false;
        public string BtnOKText = "";
        public string BtnNOKText = "";
        public decimal TimeOut = 0;

        Stopwatch stopwatchTotal = new Stopwatch();
        bool stopExecution = false;
        Timer timer = new Timer();
        TimeSpan timeSpanTotal = new TimeSpan();

        public frmShowDialogExecutionStep()
        {
            InitializeComponent();
            
        }

        private void frmShowDialogExecutionStep_Load(object sender, System.EventArgs e)
        {
            timer.Tick += new EventHandler(timer_tick);
            timer.Interval = 100; //100 ms
            timer.Enabled = true;

            timeSpanTotal = TimeSpan.Zero;
            stopwatchTotal.Reset();

            timeSpanTotal = new TimeSpan((int)TimeOut*10000000);
            lblTitle.Text = Title;
            lblMessage.Text = Message == null ? "" : Message.ToLowerInvariant();
            btnOK.Text = BtnOKText;
            btnNOK.Text = BtnNOKText;
            if (btnNOK.Text == "")
                btnNOK.Visible = false;

            stopwatchTotal.Reset();
            stopwatchTotal.Start();
        }

        public void timer_tick(object source, EventArgs e)
        {
            if (!stopwatchTotal.IsRunning) return;

            var time = stopwatchTotal.Elapsed;
            lblTImeout.Text = String.Format("{0:00}:{1:00}:{2:00}", time.Hours, time.Minutes, time.Seconds);

            if (TimeOut > 0)
            {
                if (time > timeSpanTotal)
                {
                    stopwatchTotal.Stop();
                    this.Close();
                }
                    
            }
        }

        private void btnOK_Click(object sender, System.EventArgs e)
        {
            Result = true;
            this.Dispose();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            Result = false;
            this.Dispose();
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Dispose();
        }

        
    }
}
