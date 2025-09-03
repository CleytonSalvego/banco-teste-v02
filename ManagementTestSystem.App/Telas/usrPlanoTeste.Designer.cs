using ManagementTestSystem.App.Pages.TestPlan;
using System.Windows.Forms;

namespace ManagementTestSystem.App.Pages.Telas
{
    partial class usrPlanoTeste
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(usrPlanoTeste));
            Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.Common.Layouts.JanusLayoutReference grdList_DesignTimeLayout_Reference_0 = new Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column0.Image");
            Janus.Windows.Common.Layouts.JanusLayoutReference grdList_DesignTimeLayout_Reference_1 = new Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column1.Image");
            Janus.Windows.Common.Layouts.JanusLayoutReference grdList_DesignTimeLayout_Reference_2 = new Janus.Windows.Common.Layouts.JanusLayoutReference("GridEXLayoutData.RootTable.Columns.Column2.Image");
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTestPlanDescription = new System.Windows.Forms.Label();
            this.lblTestPlanName = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtTestPlanName = new System.Windows.Forms.TextBox();
            this.txtTestPlanDescription = new System.Windows.Forms.TextBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.PictureBox();
            this.btnExecute = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.txtLogs = new System.Windows.Forms.TextBox();
            this.trvMain = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTestPlanExecution = new System.Windows.Forms.Panel();
            this.btnVisualizar = new System.Windows.Forms.Button();
            this.btnHistorico = new System.Windows.Forms.Button();
            this.btnCarregar = new System.Windows.Forms.Button();
            this.progressBarDuration = new Janus.Windows.EditControls.UIProgressBar();
            this.lblDurationTotal = new System.Windows.Forms.Label();
            this.grdList = new Janus.Windows.GridEX.GridEX();
            this.btnClose = new System.Windows.Forms.Button();
            this.timerExecution = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelSettingStep = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnStop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnExecute)).BeginInit();
            this.panelMain.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.panelTestPlanExecution.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).BeginInit();
            this.panelSettingStep.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.panel1);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1474, 39);
            this.panelHeader.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTestPlanDescription);
            this.panel1.Controls.Add(this.lblTestPlanName);
            this.panel1.Controls.Add(this.lblNome);
            this.panel1.Controls.Add(this.txtTestPlanName);
            this.panel1.Controls.Add(this.txtTestPlanDescription);
            this.panel1.Controls.Add(this.txtNome);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1474, 33);
            this.panel1.TabIndex = 11;
            // 
            // lblTestPlanDescription
            // 
            this.lblTestPlanDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTestPlanDescription.AutoSize = true;
            this.lblTestPlanDescription.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTestPlanDescription.Location = new System.Drawing.Point(357, 7);
            this.lblTestPlanDescription.Name = "lblTestPlanDescription";
            this.lblTestPlanDescription.Size = new System.Drawing.Size(291, 19);
            this.lblTestPlanDescription.TabIndex = 17;
            this.lblTestPlanDescription.Text = "Duplo click para informar uma descrição";
            this.lblTestPlanDescription.Visible = false;
            this.lblTestPlanDescription.DoubleClick += new System.EventHandler(this.lblTestPlanDescription_DoubleClick);
            // 
            // lblTestPlanName
            // 
            this.lblTestPlanName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTestPlanName.AutoSize = true;
            this.lblTestPlanName.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTestPlanName.Location = new System.Drawing.Point(204, 7);
            this.lblTestPlanName.Name = "lblTestPlanName";
            this.lblTestPlanName.Size = new System.Drawing.Size(206, 19);
            this.lblTestPlanName.TabIndex = 16;
            this.lblTestPlanName.Text = "Duplico click para renomear";
            this.lblTestPlanName.Visible = false;
            this.lblTestPlanName.DoubleClick += new System.EventHandler(this.lblTestPlanName_DoubleClick);
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.ForeColor = System.Drawing.Color.DimGray;
            this.lblNome.Location = new System.Drawing.Point(-1, 8);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(57, 19);
            this.lblNome.TabIndex = 10;
            this.lblNome.Text = "Nome";
            this.lblNome.DoubleClick += new System.EventHandler(this.lblNome_DoubleClick);
            // 
            // txtTestPlanName
            // 
            this.txtTestPlanName.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTestPlanName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTestPlanName.Location = new System.Drawing.Point(142, 8);
            this.txtTestPlanName.Name = "txtTestPlanName";
            this.txtTestPlanName.Size = new System.Drawing.Size(159, 20);
            this.txtTestPlanName.TabIndex = 18;
            this.txtTestPlanName.Leave += new System.EventHandler(this.txtTestPlanName_Leave);
            // 
            // txtTestPlanDescription
            // 
            this.txtTestPlanDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTestPlanDescription.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTestPlanDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTestPlanDescription.Location = new System.Drawing.Point(361, 8);
            this.txtTestPlanDescription.Name = "txtTestPlanDescription";
            this.txtTestPlanDescription.Size = new System.Drawing.Size(1099, 20);
            this.txtTestPlanDescription.TabIndex = 19;
            this.txtTestPlanDescription.Leave += new System.EventHandler(this.txtTestPlanDescription_Leave);
            // 
            // txtNome
            // 
            this.txtNome.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Location = new System.Drawing.Point(3, 8);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(195, 20);
            this.txtNome.TabIndex = 20;
            this.txtNome.Visible = false;
            this.txtNome.Leave += new System.EventHandler(this.txtNome_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(4, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 26);
            this.label1.TabIndex = 10;
            this.label1.Text = "Test Plan";
            // 
            // btnStop
            // 
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.Image = ((System.Drawing.Image)(resources.GetObject("btnStop.Image")));
            this.btnStop.Location = new System.Drawing.Point(29, 6);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(16, 16);
            this.btnStop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnStop.TabIndex = 14;
            this.btnStop.TabStop = false;
            this.toolTip1.SetToolTip(this.btnStop, "Stop");
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnExecute
            // 
            this.btnExecute.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExecute.Image = ((System.Drawing.Image)(resources.GetObject("btnExecute.Image")));
            this.btnExecute.Location = new System.Drawing.Point(7, 6);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Size = new System.Drawing.Size(16, 16);
            this.btnExecute.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnExecute.TabIndex = 13;
            this.btnExecute.TabStop = false;
            this.toolTip1.SetToolTip(this.btnExecute, "Execute");
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 39);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1474, 11);
            this.panel2.TabIndex = 11;
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.txtLogs);
            this.panelMain.Controls.Add(this.trvMain);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMain.Location = new System.Drawing.Point(0, 50);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(304, 714);
            this.panelMain.TabIndex = 12;
            // 
            // txtLogs
            // 
            this.txtLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLogs.BackColor = System.Drawing.Color.Gainsboro;
            this.txtLogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogs.Location = new System.Drawing.Point(3, 393);
            this.txtLogs.Multiline = true;
            this.txtLogs.Name = "txtLogs";
            this.txtLogs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLogs.Size = new System.Drawing.Size(293, 314);
            this.txtLogs.TabIndex = 20;
            this.txtLogs.Text = "Logs";
            // 
            // trvMain
            // 
            this.trvMain.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.trvMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.trvMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.trvMain.ContextMenuStrip = this.contextMenuStrip1;
            this.trvMain.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvMain.Location = new System.Drawing.Point(3, 0);
            this.trvMain.Name = "trvMain";
            this.trvMain.Size = new System.Drawing.Size(298, 387);
            this.trvMain.TabIndex = 0;
            this.trvMain.BeforeCollapse += new System.Windows.Forms.TreeViewCancelEventHandler(this.trvMain_BeforeCollapse);
            this.trvMain.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvMain_AfterSelect);
            this.trvMain.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvMain_NodeMouseDoubleClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.removeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(122, 48);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.editToolStripMenuItem.Text = "Editar";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.removeToolStripMenuItem.Text = "Remover";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.removeToolStripMenuItem_Click);
            // 
            // panelTestPlanExecution
            // 
            this.panelTestPlanExecution.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTestPlanExecution.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelTestPlanExecution.Controls.Add(this.btnVisualizar);
            this.panelTestPlanExecution.Controls.Add(this.btnHistorico);
            this.panelTestPlanExecution.Controls.Add(this.btnCarregar);
            this.panelTestPlanExecution.Controls.Add(this.progressBarDuration);
            this.panelTestPlanExecution.Controls.Add(this.lblDurationTotal);
            this.panelTestPlanExecution.Controls.Add(this.grdList);
            this.panelTestPlanExecution.Controls.Add(this.btnExecute);
            this.panelTestPlanExecution.Controls.Add(this.btnStop);
            this.panelTestPlanExecution.Location = new System.Drawing.Point(310, 50);
            this.panelTestPlanExecution.Name = "panelTestPlanExecution";
            this.panelTestPlanExecution.Size = new System.Drawing.Size(722, 714);
            this.panelTestPlanExecution.TabIndex = 13;
            // 
            // btnVisualizar
            // 
            this.btnVisualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVisualizar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnVisualizar.FlatAppearance.BorderSize = 0;
            this.btnVisualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisualizar.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisualizar.ForeColor = System.Drawing.Color.DimGray;
            this.btnVisualizar.Location = new System.Drawing.Point(217, 672);
            this.btnVisualizar.Name = "btnVisualizar";
            this.btnVisualizar.Size = new System.Drawing.Size(99, 35);
            this.btnVisualizar.TabIndex = 24;
            this.btnVisualizar.Text = "Gráfico";
            this.btnVisualizar.UseVisualStyleBackColor = false;
            this.btnVisualizar.Click += new System.EventHandler(this.btnVisualizar_Click);
            // 
            // btnHistorico
            // 
            this.btnHistorico.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHistorico.BackColor = System.Drawing.Color.Gainsboro;
            this.btnHistorico.FlatAppearance.BorderSize = 0;
            this.btnHistorico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistorico.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistorico.ForeColor = System.Drawing.Color.DimGray;
            this.btnHistorico.Location = new System.Drawing.Point(112, 672);
            this.btnHistorico.Name = "btnHistorico";
            this.btnHistorico.Size = new System.Drawing.Size(99, 35);
            this.btnHistorico.TabIndex = 23;
            this.btnHistorico.Text = "Histórico";
            this.btnHistorico.UseVisualStyleBackColor = false;
            this.btnHistorico.Click += new System.EventHandler(this.btnHistorico_Click);
            // 
            // btnCarregar
            // 
            this.btnCarregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCarregar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCarregar.FlatAppearance.BorderSize = 0;
            this.btnCarregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarregar.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCarregar.ForeColor = System.Drawing.Color.DimGray;
            this.btnCarregar.Location = new System.Drawing.Point(7, 672);
            this.btnCarregar.Name = "btnCarregar";
            this.btnCarregar.Size = new System.Drawing.Size(99, 35);
            this.btnCarregar.TabIndex = 22;
            this.btnCarregar.Text = "Carregar";
            this.btnCarregar.UseVisualStyleBackColor = false;
            this.btnCarregar.Click += new System.EventHandler(this.btnCarregar_Click);
            // 
            // progressBarDuration
            // 
            this.progressBarDuration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBarDuration.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.progressBarDuration.BorderStyle = Janus.Windows.UI.BorderStyle.Flat;
            this.progressBarDuration.FlatBorderColor = System.Drawing.Color.WhiteSmoke;
            this.progressBarDuration.Location = new System.Drawing.Point(106, 7);
            this.progressBarDuration.Name = "progressBarDuration";
            this.progressBarDuration.Size = new System.Drawing.Size(610, 15);
            this.progressBarDuration.TabIndex = 21;
            this.toolTip1.SetToolTip(this.progressBarDuration, "Progress Bar");
            this.progressBarDuration.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
            // 
            // lblDurationTotal
            // 
            this.lblDurationTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDurationTotal.AutoSize = true;
            this.lblDurationTotal.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDurationTotal.Location = new System.Drawing.Point(51, 7);
            this.lblDurationTotal.Name = "lblDurationTotal";
            this.lblDurationTotal.Size = new System.Drawing.Size(49, 15);
            this.lblDurationTotal.TabIndex = 18;
            this.lblDurationTotal.Text = "00:00:00";
            this.toolTip1.SetToolTip(this.lblDurationTotal, "Total Duration");
            // 
            // grdList
            // 
            this.grdList.AllowColumnDrag = false;
            this.grdList.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdList.AlternatingColors = true;
            this.grdList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdList.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grdList.BlendColor = System.Drawing.Color.WhiteSmoke;
            this.grdList.BorderStyle = Janus.Windows.GridEX.BorderStyle.Sunken;
            this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><GroupByBoxInfo>Arrast" +
    "e o Cabeçalho da Coluna aqui para Agrupar</GroupByBoxInfo></LocalizableData>";
            this.grdList.ColumnAutoResize = true;
            this.grdList.DataMember = "TableMain";
            grdList_DesignTimeLayout_Reference_0.Instance = ((object)(resources.GetObject("grdList_DesignTimeLayout_Reference_0.Instance")));
            grdList_DesignTimeLayout_Reference_1.Instance = ((object)(resources.GetObject("grdList_DesignTimeLayout_Reference_1.Instance")));
            grdList_DesignTimeLayout_Reference_2.Instance = ((object)(resources.GetObject("grdList_DesignTimeLayout_Reference_2.Instance")));
            grdList_DesignTimeLayout.LayoutReferences.AddRange(new Janus.Windows.Common.Layouts.JanusLayoutReference[] {
            grdList_DesignTimeLayout_Reference_0,
            grdList_DesignTimeLayout_Reference_1,
            grdList_DesignTimeLayout_Reference_2});
            grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
            this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
            this.grdList.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
            this.grdList.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdList.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdList.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdList.FocusCellFormatStyle.BackColor = System.Drawing.SystemColors.Info;
            this.grdList.FocusStyle = Janus.Windows.GridEX.FocusStyle.None;
            this.grdList.Font = new System.Drawing.Font("Arial", 8.25F);
            this.grdList.GridLineColor = System.Drawing.Color.DimGray;
            this.grdList.GridLineStyle = Janus.Windows.GridEX.GridLineStyle.Solid;
            this.grdList.GroupByBoxInfoFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(206)))), ((int)(((byte)(212)))));
            this.grdList.GroupByBoxVisible = false;
            this.grdList.GroupRowVisualStyle = Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
            this.grdList.GroupTotals = Janus.Windows.GridEX.GroupTotals.ExpandedGroup;
            this.grdList.HeaderFormatStyle.BackColorGradient = System.Drawing.Color.White;
            this.grdList.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.Hierarchical = true;
            this.grdList.Location = new System.Drawing.Point(3, 28);
            this.grdList.Name = "grdList";
            this.grdList.Office2007ColorScheme = Janus.Windows.GridEX.Office2007ColorScheme.Custom;
            this.grdList.Office2007CustomColor = System.Drawing.Color.WhiteSmoke;
            this.grdList.RowFormatStyle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grdList.ScrollBars = Janus.Windows.GridEX.ScrollBars.Both;
            this.grdList.SelectedFormatStyle.BackColor = System.Drawing.Color.Empty;
            this.grdList.SelectedFormatStyle.ForeColor = System.Drawing.Color.Empty;
            this.grdList.SelectedInactiveFormatStyle.BackColor = System.Drawing.Color.Empty;
            this.grdList.Size = new System.Drawing.Size(713, 638);
            this.grdList.TabIndex = 11;
            this.grdList.TabStop = false;
            this.grdList.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdList.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdList.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
            this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.grdList.RowDoubleClick += new Janus.Windows.GridEX.RowActionEventHandler(this.grdList_RowDoubleClick);
            this.grdList.Click += new System.EventHandler(this.grdList_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Gainsboro;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.DimGray;
            this.btnClose.Location = new System.Drawing.Point(1372, 722);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(99, 35);
            this.btnClose.TabIndex = 19;
            this.btnClose.Text = "Fechar";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelSettingStep
            // 
            this.panelSettingStep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSettingStep.BackColor = System.Drawing.SystemColors.Control;
            this.panelSettingStep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSettingStep.Controls.Add(this.label4);
            this.panelSettingStep.Location = new System.Drawing.Point(1038, 50);
            this.panelSettingStep.Name = "panelSettingStep";
            this.panelSettingStep.Size = new System.Drawing.Size(433, 666);
            this.panelSettingStep.TabIndex = 14;
            this.panelSettingStep.VisibleChanged += new System.EventHandler(this.panelSettingStep_VisibleChanged);
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(0, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(432, 2);
            this.label4.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.Gainsboro;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.DimGray;
            this.button1.Location = new System.Drawing.Point(1267, 722);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(99, 35);
            this.button1.TabIndex = 20;
            this.button1.Text = "Salvar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNovo.BackColor = System.Drawing.Color.Gainsboro;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNovo.ForeColor = System.Drawing.Color.DimGray;
            this.btnNovo.Location = new System.Drawing.Point(1162, 722);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(99, 35);
            this.btnNovo.TabIndex = 21;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // usrPlanoTeste
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panelTestPlanExecution);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSettingStep);
            this.Name = "usrPlanoTeste";
            this.Size = new System.Drawing.Size(1474, 764);
            this.Load += new System.EventHandler(this.usrPlanoTeste_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnStop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnExecute)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.panelTestPlanExecution.ResumeLayout(false);
            this.panelTestPlanExecution.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).EndInit();
            this.panelSettingStep.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox btnStop;
        private System.Windows.Forms.PictureBox btnExecute;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.TreeView trvMain;
        private System.Windows.Forms.Label lblTestPlanDescription;
        private System.Windows.Forms.Label lblTestPlanName;
        private Panel panelTestPlanExecution;
        internal Janus.Windows.GridEX.GridEX grdList;
        private Button btnClose;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem removeToolStripMenuItem;
        private Label lblDurationTotal;
        private Janus.Windows.EditControls.UIProgressBar progressBarDuration;
        private Timer timerExecution;
        private ToolTip toolTip1;
        private TextBox txtTestPlanName;
        private TextBox txtTestPlanDescription;
        private Panel panelSettingStep;
        private Label label4;
        private Button button1;
        private TextBox txtLogs;
        private Button btnCarregar;
        private Button btnNovo;
        private TextBox txtNome;
        private ToolStripMenuItem editToolStripMenuItem;
        private Button btnHistorico;
        private Button btnVisualizar;
    }
}
