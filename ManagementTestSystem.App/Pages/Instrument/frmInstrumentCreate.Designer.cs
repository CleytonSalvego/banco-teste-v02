namespace ManagementTestSystem.App.Pages.Instrument
{
    partial class frmInstrumentCreate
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInstrumentCreate));
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem7 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem8 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem9 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem10 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem11 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem12 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.GridEX.GridEXLayout grdCommand_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpFilter = new Janus.Windows.EditControls.UIGroupBox();
            this.cboInterface = new Janus.Windows.EditControls.UIComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboProtocol = new Janus.Windows.EditControls.UIComboBox();
            this.txtDescription = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtIdentifier = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblIdentifier = new System.Windows.Forms.Label();
            this.lblProtocol = new System.Windows.Forms.Label();
            this.txtName = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblName = new System.Windows.Forms.Label();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.cboCommandInterface = new Janus.Windows.EditControls.UIComboBox();
            this.lblCommandInterface = new System.Windows.Forms.Label();
            this.txtCommandCommand = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblCommandCommand = new System.Windows.Forms.Label();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.txtCommandDescription = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblCommandDescription = new System.Windows.Forms.Label();
            this.grdCommand = new Janus.Windows.GridEX.GridEX();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpFilter)).BeginInit();
            this.grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdCommand)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.btnClose);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1077, 45);
            this.panelHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(1036, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(29, 30);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.btnClose.TabIndex = 10;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Instrument - Create";
            // 
            // grpFilter
            // 
            this.grpFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilter.BackColor = System.Drawing.Color.Transparent;
            this.grpFilter.Controls.Add(this.cboInterface);
            this.grpFilter.Controls.Add(this.label2);
            this.grpFilter.Controls.Add(this.cboProtocol);
            this.grpFilter.Controls.Add(this.txtDescription);
            this.grpFilter.Controls.Add(this.lblDescription);
            this.grpFilter.Controls.Add(this.txtIdentifier);
            this.grpFilter.Controls.Add(this.lblIdentifier);
            this.grpFilter.Controls.Add(this.lblProtocol);
            this.grpFilter.Controls.Add(this.txtName);
            this.grpFilter.Controls.Add(this.lblName);
            this.grpFilter.Location = new System.Drawing.Point(4, 51);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1069, 65);
            this.grpFilter.TabIndex = 1;
            // 
            // cboInterface
            // 
            this.cboInterface.AutoSize = false;
            this.cboInterface.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem7.FormatStyle.Alpha = 0;
            uiComboBoxItem7.IsSeparator = false;
            uiComboBoxItem7.Text = "SIM";
            uiComboBoxItem7.Value = true;
            uiComboBoxItem8.FormatStyle.Alpha = 0;
            uiComboBoxItem8.IsSeparator = false;
            uiComboBoxItem8.Text = "NÃO";
            uiComboBoxItem8.Value = false;
            this.cboInterface.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem7,
            uiComboBoxItem8});
            this.cboInterface.Location = new System.Drawing.Point(907, 29);
            this.cboInterface.Name = "cboInterface";
            this.cboInterface.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboInterface.Size = new System.Drawing.Size(154, 20);
            this.cboInterface.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(904, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Interface:";
            // 
            // cboProtocol
            // 
            this.cboProtocol.AutoSize = false;
            this.cboProtocol.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem9.FormatStyle.Alpha = 0;
            uiComboBoxItem9.IsSeparator = false;
            uiComboBoxItem9.Text = "SIM";
            uiComboBoxItem9.Value = true;
            uiComboBoxItem10.FormatStyle.Alpha = 0;
            uiComboBoxItem10.IsSeparator = false;
            uiComboBoxItem10.Text = "NÃO";
            uiComboBoxItem10.Value = false;
            this.cboProtocol.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem9,
            uiComboBoxItem10});
            this.cboProtocol.Location = new System.Drawing.Point(747, 29);
            this.cboProtocol.Name = "cboProtocol";
            this.cboProtocol.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboProtocol.Size = new System.Drawing.Size(154, 20);
            this.cboProtocol.TabIndex = 7;
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.White;
            this.txtDescription.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDescription.Location = new System.Drawing.Point(332, 29);
            this.txtDescription.MaxLength = 50;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(409, 20);
            this.txtDescription.TabIndex = 5;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescription.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDescription.Location = new System.Drawing.Point(329, 12);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(63, 13);
            this.lblDescription.TabIndex = 4;
            this.lblDescription.Text = "Description:";
            // 
            // txtIdentifier
            // 
            this.txtIdentifier.BackColor = System.Drawing.Color.White;
            this.txtIdentifier.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtIdentifier.Location = new System.Drawing.Point(172, 29);
            this.txtIdentifier.MaxLength = 50;
            this.txtIdentifier.Name = "txtIdentifier";
            this.txtIdentifier.Size = new System.Drawing.Size(154, 20);
            this.txtIdentifier.TabIndex = 3;
            // 
            // lblIdentifier
            // 
            this.lblIdentifier.AutoSize = true;
            this.lblIdentifier.ForeColor = System.Drawing.Color.DimGray;
            this.lblIdentifier.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblIdentifier.Location = new System.Drawing.Point(169, 12);
            this.lblIdentifier.Name = "lblIdentifier";
            this.lblIdentifier.Size = new System.Drawing.Size(50, 13);
            this.lblIdentifier.TabIndex = 2;
            this.lblIdentifier.Text = "Identifier:";
            // 
            // lblProtocol
            // 
            this.lblProtocol.AutoSize = true;
            this.lblProtocol.ForeColor = System.Drawing.Color.DimGray;
            this.lblProtocol.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblProtocol.Location = new System.Drawing.Point(744, 12);
            this.lblProtocol.Name = "lblProtocol";
            this.lblProtocol.Size = new System.Drawing.Size(49, 13);
            this.lblProtocol.TabIndex = 6;
            this.lblProtocol.Text = "Protocol:";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtName.FlatBorderColor = System.Drawing.Color.WhiteSmoke;
            this.txtName.Location = new System.Drawing.Point(12, 29);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(154, 20);
            this.txtName.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.DimGray;
            this.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblName.Location = new System.Drawing.Point(9, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.uiGroupBox1.Controls.Add(this.cboCommandInterface);
            this.uiGroupBox1.Controls.Add(this.lblCommandInterface);
            this.uiGroupBox1.Controls.Add(this.txtCommandCommand);
            this.uiGroupBox1.Controls.Add(this.lblCommandCommand);
            this.uiGroupBox1.Controls.Add(this.btnInsert);
            this.uiGroupBox1.Controls.Add(this.btnRemove);
            this.uiGroupBox1.Controls.Add(this.txtCommandDescription);
            this.uiGroupBox1.Controls.Add(this.lblCommandDescription);
            this.uiGroupBox1.Location = new System.Drawing.Point(4, 122);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(1069, 108);
            this.uiGroupBox1.TabIndex = 2;
            this.uiGroupBox1.Text = "Command";
            // 
            // cboCommandInterface
            // 
            this.cboCommandInterface.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCommandInterface.AutoSize = false;
            this.cboCommandInterface.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem11.FormatStyle.Alpha = 0;
            uiComboBoxItem11.IsSeparator = false;
            uiComboBoxItem11.Text = "SIM";
            uiComboBoxItem11.Value = true;
            uiComboBoxItem12.FormatStyle.Alpha = 0;
            uiComboBoxItem12.IsSeparator = false;
            uiComboBoxItem12.Text = "NÃO";
            uiComboBoxItem12.Value = false;
            this.cboCommandInterface.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem11,
            uiComboBoxItem12});
            this.cboCommandInterface.Location = new System.Drawing.Point(332, 36);
            this.cboCommandInterface.Name = "cboCommandInterface";
            this.cboCommandInterface.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboCommandInterface.Size = new System.Drawing.Size(409, 20);
            this.cboCommandInterface.TabIndex = 3;
            // 
            // lblCommandInterface
            // 
            this.lblCommandInterface.AutoSize = true;
            this.lblCommandInterface.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandInterface.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandInterface.Location = new System.Drawing.Point(329, 19);
            this.lblCommandInterface.Name = "lblCommandInterface";
            this.lblCommandInterface.Size = new System.Drawing.Size(119, 13);
            this.lblCommandInterface.TabIndex = 2;
            this.lblCommandInterface.Text = "Comunication Interface:";
            // 
            // txtCommandCommand
            // 
            this.txtCommandCommand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCommandCommand.BackColor = System.Drawing.Color.White;
            this.txtCommandCommand.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCommandCommand.Location = new System.Drawing.Point(16, 76);
            this.txtCommandCommand.MaxLength = 50;
            this.txtCommandCommand.Name = "txtCommandCommand";
            this.txtCommandCommand.Size = new System.Drawing.Size(725, 20);
            this.txtCommandCommand.TabIndex = 5;
            // 
            // lblCommandCommand
            // 
            this.lblCommandCommand.AutoSize = true;
            this.lblCommandCommand.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandCommand.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandCommand.Location = new System.Drawing.Point(13, 59);
            this.lblCommandCommand.Name = "lblCommandCommand";
            this.lblCommandCommand.Size = new System.Drawing.Size(57, 13);
            this.lblCommandCommand.TabIndex = 4;
            this.lblCommandCommand.Text = "Command:";
            // 
            // btnInsert
            // 
            this.btnInsert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInsert.BackColor = System.Drawing.Color.Gainsboro;
            this.btnInsert.FlatAppearance.BorderSize = 0;
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsert.ForeColor = System.Drawing.Color.DimGray;
            this.btnInsert.Location = new System.Drawing.Point(857, 37);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(99, 35);
            this.btnInsert.TabIndex = 6;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = false;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemove.BackColor = System.Drawing.Color.Gainsboro;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.ForeColor = System.Drawing.Color.DimGray;
            this.btnRemove.Location = new System.Drawing.Point(962, 37);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(99, 35);
            this.btnRemove.TabIndex = 7;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            // 
            // txtCommandDescription
            // 
            this.txtCommandDescription.BackColor = System.Drawing.Color.White;
            this.txtCommandDescription.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCommandDescription.Location = new System.Drawing.Point(16, 36);
            this.txtCommandDescription.MaxLength = 50;
            this.txtCommandDescription.Name = "txtCommandDescription";
            this.txtCommandDescription.Size = new System.Drawing.Size(310, 20);
            this.txtCommandDescription.TabIndex = 1;
            // 
            // lblCommandDescription
            // 
            this.lblCommandDescription.AutoSize = true;
            this.lblCommandDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandDescription.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandDescription.Location = new System.Drawing.Point(13, 20);
            this.lblCommandDescription.Name = "lblCommandDescription";
            this.lblCommandDescription.Size = new System.Drawing.Size(63, 13);
            this.lblCommandDescription.TabIndex = 0;
            this.lblCommandDescription.Text = "Description:";
            // 
            // grdCommand
            // 
            this.grdCommand.AlternatingColors = true;
            this.grdCommand.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdCommand.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grdCommand.BlendColor = System.Drawing.Color.WhiteSmoke;
            this.grdCommand.BorderStyle = Janus.Windows.GridEX.BorderStyle.Sunken;
            this.grdCommand.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><GroupByBoxInfo>Arrast" +
    "e o Cabeçalho da Coluna aqui para Agrupar</GroupByBoxInfo></LocalizableData>";
            this.grdCommand.ColumnAutoResize = true;
            this.grdCommand.DataMember = "Table1";
            grdCommand_DesignTimeLayout.LayoutString = resources.GetString("grdCommand_DesignTimeLayout.LayoutString");
            this.grdCommand.DesignTimeLayout = grdCommand_DesignTimeLayout;
            this.grdCommand.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
            this.grdCommand.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdCommand.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdCommand.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenReturnKeyIsPressed;
            this.grdCommand.FocusCellFormatStyle.BackColor = System.Drawing.SystemColors.Info;
            this.grdCommand.FocusStyle = Janus.Windows.GridEX.FocusStyle.None;
            this.grdCommand.Font = new System.Drawing.Font("Arial", 8.25F);
            this.grdCommand.GridLineColor = System.Drawing.Color.DimGray;
            this.grdCommand.GridLineStyle = Janus.Windows.GridEX.GridLineStyle.Solid;
            this.grdCommand.GroupByBoxInfoFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(206)))), ((int)(((byte)(212)))));
            this.grdCommand.GroupByBoxVisible = false;
            this.grdCommand.GroupRowVisualStyle = Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
            this.grdCommand.GroupTotals = Janus.Windows.GridEX.GroupTotals.ExpandedGroup;
            this.grdCommand.HeaderFormatStyle.BackColorGradient = System.Drawing.Color.White;
            this.grdCommand.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdCommand.Location = new System.Drawing.Point(4, 236);
            this.grdCommand.Name = "grdCommand";
            this.grdCommand.Office2007ColorScheme = Janus.Windows.GridEX.Office2007ColorScheme.Custom;
            this.grdCommand.Office2007CustomColor = System.Drawing.Color.WhiteSmoke;
            this.grdCommand.RowFormatStyle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grdCommand.ScrollBars = Janus.Windows.GridEX.ScrollBars.Both;
            this.grdCommand.SelectedFormatStyle.BackColor = System.Drawing.Color.Empty;
            this.grdCommand.SelectedFormatStyle.ForeColor = System.Drawing.Color.Empty;
            this.grdCommand.SelectedInactiveFormatStyle.BackColor = System.Drawing.Color.Empty;
            this.grdCommand.Size = new System.Drawing.Size(1069, 316);
            this.grdCommand.TabIndex = 3;
            this.grdCommand.TabStop = false;
            this.grdCommand.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdCommand.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdCommand.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdCommand.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
            this.grdCommand.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.Gainsboro;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.DimGray;
            this.btnBack.Location = new System.Drawing.Point(966, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(99, 35);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.DimGray;
            this.btnSave.Location = new System.Drawing.Point(861, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(99, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnBack);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 548);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1077, 45);
            this.panelFooter.TabIndex = 4;
            // 
            // frmInstrumentCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1077, 593);
            this.ControlBox = false;
            this.Controls.Add(this.grdCommand);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmInstrumentCreate";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.frmInstrumentCreate_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpFilter)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdCommand)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.EditControls.UIGroupBox grpFilter;
        internal System.Windows.Forms.Label lblProtocol;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtIdentifier;
        internal System.Windows.Forms.Label lblIdentifier;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtName;
        internal System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox btnClose;
        internal Janus.Windows.EditControls.UIComboBox cboProtocol;
        internal Janus.Windows.EditControls.UIComboBox cboInterface;
        internal System.Windows.Forms.Label label2;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtDescription;
        internal System.Windows.Forms.Label lblDescription;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtCommandDescription;
        internal System.Windows.Forms.Label lblCommandDescription;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnRemove;
        internal Janus.Windows.GridEX.GridEX grdCommand;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panelFooter;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtCommandCommand;
        internal System.Windows.Forms.Label lblCommandCommand;
        internal Janus.Windows.EditControls.UIComboBox cboCommandInterface;
        internal System.Windows.Forms.Label lblCommandInterface;
    }
}