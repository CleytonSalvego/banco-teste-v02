namespace ManagementTestSystem.App.Pages.Interface
{
    partial class frmInterfaceCreate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInterfaceCreate));
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem1 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem2 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem4 = new Janus.Windows.EditControls.UIComboBoxItem();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.txtCommandCurrent = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblCommandCurrent = new System.Windows.Forms.Label();
            this.txtCommandVoltage = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblCommandVoltage = new System.Windows.Forms.Label();
            this.txtCommandPower = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblCommandPower = new System.Windows.Forms.Label();
            this.txtCommandBaudRate = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblCommandBaudRate = new System.Windows.Forms.Label();
            this.cboCommandModule = new Janus.Windows.EditControls.UIComboBox();
            this.lblCommandModule = new System.Windows.Forms.Label();
            this.cboCommandInOutType = new Janus.Windows.EditControls.UIComboBox();
            this.lblCommandType = new System.Windows.Forms.Label();
            this.txtCommandCode = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblCommandCode = new System.Windows.Forms.Label();
            this.txtCommandIdentifier = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblCommandIdentifier = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.btnClose);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(678, 45);
            this.panelHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(637, 2);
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
            this.label1.Size = new System.Drawing.Size(174, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Interface - Create";
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.btnSave);
            this.panelFooter.Controls.Add(this.btnBack);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 558);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(678, 45);
            this.panelFooter.TabIndex = 5;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.DimGray;
            this.btnSave.Location = new System.Drawing.Point(462, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(99, 35);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.Gainsboro;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.DimGray;
            this.btnBack.Location = new System.Drawing.Point(567, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(99, 35);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.uiGroupBox1.Controls.Add(this.txtCommandCurrent);
            this.uiGroupBox1.Controls.Add(this.lblCommandCurrent);
            this.uiGroupBox1.Controls.Add(this.txtCommandVoltage);
            this.uiGroupBox1.Controls.Add(this.lblCommandVoltage);
            this.uiGroupBox1.Controls.Add(this.txtCommandPower);
            this.uiGroupBox1.Controls.Add(this.lblCommandPower);
            this.uiGroupBox1.Controls.Add(this.txtCommandBaudRate);
            this.uiGroupBox1.Controls.Add(this.lblCommandBaudRate);
            this.uiGroupBox1.Controls.Add(this.cboCommandModule);
            this.uiGroupBox1.Controls.Add(this.lblCommandModule);
            this.uiGroupBox1.Controls.Add(this.cboCommandInOutType);
            this.uiGroupBox1.Controls.Add(this.lblCommandType);
            this.uiGroupBox1.Controls.Add(this.txtCommandCode);
            this.uiGroupBox1.Controls.Add(this.lblCommandCode);
            this.uiGroupBox1.Controls.Add(this.txtCommandIdentifier);
            this.uiGroupBox1.Controls.Add(this.lblCommandIdentifier);
            this.uiGroupBox1.Location = new System.Drawing.Point(9, 51);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(660, 115);
            this.uiGroupBox1.TabIndex = 1;
            this.uiGroupBox1.Text = "Command";
            // 
            // txtCommandCurrent
            // 
            this.txtCommandCurrent.DecimalDigits = 0;
            this.txtCommandCurrent.Location = new System.Drawing.Point(492, 76);
            this.txtCommandCurrent.MaxLength = 0;
            this.txtCommandCurrent.Name = "txtCommandCurrent";
            this.txtCommandCurrent.Size = new System.Drawing.Size(154, 20);
            this.txtCommandCurrent.TabIndex = 15;
            this.txtCommandCurrent.Text = "0";
            this.txtCommandCurrent.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCommandCurrent
            // 
            this.lblCommandCurrent.AutoSize = true;
            this.lblCommandCurrent.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandCurrent.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandCurrent.Location = new System.Drawing.Point(489, 59);
            this.lblCommandCurrent.Name = "lblCommandCurrent";
            this.lblCommandCurrent.Size = new System.Drawing.Size(44, 13);
            this.lblCommandCurrent.TabIndex = 14;
            this.lblCommandCurrent.Text = "Current:";
            // 
            // txtCommandVoltage
            // 
            this.txtCommandVoltage.DecimalDigits = 0;
            this.txtCommandVoltage.Location = new System.Drawing.Point(332, 76);
            this.txtCommandVoltage.MaxLength = 0;
            this.txtCommandVoltage.Name = "txtCommandVoltage";
            this.txtCommandVoltage.Size = new System.Drawing.Size(154, 20);
            this.txtCommandVoltage.TabIndex = 13;
            this.txtCommandVoltage.Text = "0";
            this.txtCommandVoltage.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCommandVoltage
            // 
            this.lblCommandVoltage.AutoSize = true;
            this.lblCommandVoltage.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandVoltage.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandVoltage.Location = new System.Drawing.Point(329, 59);
            this.lblCommandVoltage.Name = "lblCommandVoltage";
            this.lblCommandVoltage.Size = new System.Drawing.Size(46, 13);
            this.lblCommandVoltage.TabIndex = 12;
            this.lblCommandVoltage.Text = "Voltage:";
            // 
            // txtCommandPower
            // 
            this.txtCommandPower.DecimalDigits = 0;
            this.txtCommandPower.Location = new System.Drawing.Point(172, 76);
            this.txtCommandPower.MaxLength = 0;
            this.txtCommandPower.Name = "txtCommandPower";
            this.txtCommandPower.Size = new System.Drawing.Size(154, 20);
            this.txtCommandPower.TabIndex = 11;
            this.txtCommandPower.Text = "0";
            this.txtCommandPower.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCommandPower
            // 
            this.lblCommandPower.AutoSize = true;
            this.lblCommandPower.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandPower.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandPower.Location = new System.Drawing.Point(169, 59);
            this.lblCommandPower.Name = "lblCommandPower";
            this.lblCommandPower.Size = new System.Drawing.Size(40, 13);
            this.lblCommandPower.TabIndex = 10;
            this.lblCommandPower.Text = "Power:";
            // 
            // txtCommandBaudRate
            // 
            this.txtCommandBaudRate.DecimalDigits = 0;
            this.txtCommandBaudRate.Location = new System.Drawing.Point(16, 76);
            this.txtCommandBaudRate.MaxLength = 0;
            this.txtCommandBaudRate.Name = "txtCommandBaudRate";
            this.txtCommandBaudRate.Size = new System.Drawing.Size(150, 20);
            this.txtCommandBaudRate.TabIndex = 9;
            this.txtCommandBaudRate.Text = "0";
            this.txtCommandBaudRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCommandBaudRate
            // 
            this.lblCommandBaudRate.AutoSize = true;
            this.lblCommandBaudRate.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandBaudRate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandBaudRate.Location = new System.Drawing.Point(13, 59);
            this.lblCommandBaudRate.Name = "lblCommandBaudRate";
            this.lblCommandBaudRate.Size = new System.Drawing.Size(64, 13);
            this.lblCommandBaudRate.TabIndex = 8;
            this.lblCommandBaudRate.Text = " Baud Rate:";
            // 
            // cboCommandModule
            // 
            this.cboCommandModule.AutoSize = false;
            this.cboCommandModule.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem1.FormatStyle.Alpha = 0;
            uiComboBoxItem1.IsSeparator = false;
            uiComboBoxItem1.Text = "SIM";
            uiComboBoxItem1.Value = true;
            uiComboBoxItem2.FormatStyle.Alpha = 0;
            uiComboBoxItem2.IsSeparator = false;
            uiComboBoxItem2.Text = "NÃO";
            uiComboBoxItem2.Value = false;
            this.cboCommandModule.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem1,
            uiComboBoxItem2});
            this.cboCommandModule.Location = new System.Drawing.Point(492, 36);
            this.cboCommandModule.Name = "cboCommandModule";
            this.cboCommandModule.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboCommandModule.Size = new System.Drawing.Size(154, 20);
            this.cboCommandModule.TabIndex = 7;
            // 
            // lblCommandModule
            // 
            this.lblCommandModule.AutoSize = true;
            this.lblCommandModule.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandModule.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandModule.Location = new System.Drawing.Point(489, 19);
            this.lblCommandModule.Name = "lblCommandModule";
            this.lblCommandModule.Size = new System.Drawing.Size(45, 13);
            this.lblCommandModule.TabIndex = 6;
            this.lblCommandModule.Text = "Module:";
            // 
            // cboCommandInOutType
            // 
            this.cboCommandInOutType.AutoSize = false;
            this.cboCommandInOutType.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            uiComboBoxItem3.Text = "SIM";
            uiComboBoxItem3.Value = true;
            uiComboBoxItem4.FormatStyle.Alpha = 0;
            uiComboBoxItem4.IsSeparator = false;
            uiComboBoxItem4.Text = "NÃO";
            uiComboBoxItem4.Value = false;
            this.cboCommandInOutType.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem3,
            uiComboBoxItem4});
            this.cboCommandInOutType.Location = new System.Drawing.Point(332, 36);
            this.cboCommandInOutType.Name = "cboCommandInOutType";
            this.cboCommandInOutType.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboCommandInOutType.Size = new System.Drawing.Size(154, 20);
            this.cboCommandInOutType.TabIndex = 5;
            // 
            // lblCommandType
            // 
            this.lblCommandType.AutoSize = true;
            this.lblCommandType.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandType.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandType.Location = new System.Drawing.Point(329, 19);
            this.lblCommandType.Name = "lblCommandType";
            this.lblCommandType.Size = new System.Drawing.Size(34, 13);
            this.lblCommandType.TabIndex = 4;
            this.lblCommandType.Text = "Type:";
            // 
            // txtCommandCode
            // 
            this.txtCommandCode.BackColor = System.Drawing.Color.White;
            this.txtCommandCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCommandCode.Location = new System.Drawing.Point(16, 36);
            this.txtCommandCode.MaxLength = 50;
            this.txtCommandCode.Name = "txtCommandCode";
            this.txtCommandCode.Size = new System.Drawing.Size(150, 20);
            this.txtCommandCode.TabIndex = 1;
            // 
            // lblCommandCode
            // 
            this.lblCommandCode.AutoSize = true;
            this.lblCommandCode.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandCode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandCode.Location = new System.Drawing.Point(13, 20);
            this.lblCommandCode.Name = "lblCommandCode";
            this.lblCommandCode.Size = new System.Drawing.Size(35, 13);
            this.lblCommandCode.TabIndex = 0;
            this.lblCommandCode.Text = "Code:";
            // 
            // txtCommandIdentifier
            // 
            this.txtCommandIdentifier.BackColor = System.Drawing.Color.White;
            this.txtCommandIdentifier.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCommandIdentifier.FlatBorderColor = System.Drawing.Color.WhiteSmoke;
            this.txtCommandIdentifier.Location = new System.Drawing.Point(172, 36);
            this.txtCommandIdentifier.MaxLength = 50;
            this.txtCommandIdentifier.Name = "txtCommandIdentifier";
            this.txtCommandIdentifier.Size = new System.Drawing.Size(154, 20);
            this.txtCommandIdentifier.TabIndex = 3;
            // 
            // lblCommandIdentifier
            // 
            this.lblCommandIdentifier.AutoSize = true;
            this.lblCommandIdentifier.ForeColor = System.Drawing.Color.DimGray;
            this.lblCommandIdentifier.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblCommandIdentifier.Location = new System.Drawing.Point(169, 20);
            this.lblCommandIdentifier.Name = "lblCommandIdentifier";
            this.lblCommandIdentifier.Size = new System.Drawing.Size(50, 13);
            this.lblCommandIdentifier.TabIndex = 2;
            this.lblCommandIdentifier.Text = "Identifier:";
            // 
            // frmInterfaceCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(678, 603);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmInterfaceCreate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmInterfaceCreate";
            this.Load += new System.EventHandler(this.frmInterfaceCreate_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnBack;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtCommandCurrent;
        internal System.Windows.Forms.Label lblCommandCurrent;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtCommandVoltage;
        internal System.Windows.Forms.Label lblCommandVoltage;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtCommandPower;
        internal System.Windows.Forms.Label lblCommandPower;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtCommandBaudRate;
        internal System.Windows.Forms.Label lblCommandBaudRate;
        internal Janus.Windows.EditControls.UIComboBox cboCommandModule;
        internal System.Windows.Forms.Label lblCommandModule;
        internal Janus.Windows.EditControls.UIComboBox cboCommandInOutType;
        internal System.Windows.Forms.Label lblCommandType;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtCommandCode;
        internal System.Windows.Forms.Label lblCommandCode;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtCommandIdentifier;
        internal System.Windows.Forms.Label lblCommandIdentifier;
    }
}