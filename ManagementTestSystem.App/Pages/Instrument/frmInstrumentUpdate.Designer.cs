namespace ManagementTestSystem.App.Pages.Instrument
{
    partial class frmInstrumentUpdate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInstrumentUpdate));
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem4 = new Janus.Windows.EditControls.UIComboBoxItem();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpFilter = new Janus.Windows.EditControls.UIGroupBox();
            this.cboProtocol = new Janus.Windows.EditControls.UIComboBox();
            this.txtDescription = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtIdentifier = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblIdentifier = new System.Windows.Forms.Label();
            this.lblProtocol = new System.Windows.Forms.Label();
            this.txtName = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.chkLockInstrument = new Janus.Windows.EditControls.UICheckBox();
            this.chkLockQueries = new Janus.Windows.EditControls.UICheckBox();
            this.txtRetries = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblRetries = new System.Windows.Forms.Label();
            this.txtLockHoldOff = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblLockHoldoff = new System.Windows.Forms.Label();
            this.txtIOTimeout = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblIOTimeout = new System.Windows.Forms.Label();
            this.txtAddress = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpFilter)).BeginInit();
            this.grpFilter.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(770, 45);
            this.panelHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(729, 2);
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
            this.label1.Size = new System.Drawing.Size(192, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Instrument - Update";
            // 
            // grpFilter
            // 
            this.grpFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilter.BackColor = System.Drawing.Color.Transparent;
            this.grpFilter.Controls.Add(this.chkLockInstrument);
            this.grpFilter.Controls.Add(this.chkLockQueries);
            this.grpFilter.Controls.Add(this.txtRetries);
            this.grpFilter.Controls.Add(this.lblRetries);
            this.grpFilter.Controls.Add(this.txtLockHoldOff);
            this.grpFilter.Controls.Add(this.lblLockHoldoff);
            this.grpFilter.Controls.Add(this.txtIOTimeout);
            this.grpFilter.Controls.Add(this.lblIOTimeout);
            this.grpFilter.Controls.Add(this.txtAddress);
            this.grpFilter.Controls.Add(this.lblAddress);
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
            this.grpFilter.Size = new System.Drawing.Size(758, 132);
            this.grpFilter.TabIndex = 1;
            // 
            // cboProtocol
            // 
            this.cboProtocol.AutoSize = false;
            this.cboProtocol.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            uiComboBoxItem3.Text = "SIM";
            uiComboBoxItem3.Value = true;
            uiComboBoxItem4.FormatStyle.Alpha = 0;
            uiComboBoxItem4.IsSeparator = false;
            uiComboBoxItem4.Text = "NÃO";
            uiComboBoxItem4.Value = false;
            this.cboProtocol.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem3,
            uiComboBoxItem4});
            this.cboProtocol.Location = new System.Drawing.Point(12, 69);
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
            this.txtDescription.Size = new System.Drawing.Size(420, 20);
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
            this.lblProtocol.Location = new System.Drawing.Point(9, 52);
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
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.Gainsboro;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.DimGray;
            this.btnBack.Location = new System.Drawing.Point(659, 2);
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
            this.btnSave.Location = new System.Drawing.Point(554, 2);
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
            this.panelFooter.Location = new System.Drawing.Point(0, 339);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(770, 45);
            this.panelFooter.TabIndex = 4;
            // 
            // chkLockInstrument
            // 
            this.chkLockInstrument.Location = new System.Drawing.Point(172, 96);
            this.chkLockInstrument.Name = "chkLockInstrument";
            this.chkLockInstrument.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkLockInstrument.Size = new System.Drawing.Size(92, 23);
            this.chkLockInstrument.TabIndex = 25;
            this.chkLockInstrument.Text = "Lock Instrument";
            this.chkLockInstrument.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
            // 
            // chkLockQueries
            // 
            this.chkLockQueries.Location = new System.Drawing.Point(12, 96);
            this.chkLockQueries.Name = "chkLockQueries";
            this.chkLockQueries.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkLockQueries.Size = new System.Drawing.Size(92, 23);
            this.chkLockQueries.TabIndex = 24;
            this.chkLockQueries.Text = "Lock Queries";
            this.chkLockQueries.TextAlignment = Janus.Windows.EditControls.TextAlignment.Far;
            // 
            // txtRetries
            // 
            this.txtRetries.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRetries.DecimalDigits = 0;
            this.txtRetries.Location = new System.Drawing.Point(655, 70);
            this.txtRetries.MaxLength = 0;
            this.txtRetries.Name = "txtRetries";
            this.txtRetries.Size = new System.Drawing.Size(97, 20);
            this.txtRetries.TabIndex = 23;
            this.txtRetries.Text = "0";
            this.txtRetries.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRetries
            // 
            this.lblRetries.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRetries.AutoSize = true;
            this.lblRetries.ForeColor = System.Drawing.Color.DimGray;
            this.lblRetries.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblRetries.Location = new System.Drawing.Point(652, 53);
            this.lblRetries.Name = "lblRetries";
            this.lblRetries.Size = new System.Drawing.Size(40, 13);
            this.lblRetries.TabIndex = 22;
            this.lblRetries.Text = "Retries";
            // 
            // txtLockHoldOff
            // 
            this.txtLockHoldOff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLockHoldOff.DecimalDigits = 0;
            this.txtLockHoldOff.Location = new System.Drawing.Point(495, 70);
            this.txtLockHoldOff.MaxLength = 0;
            this.txtLockHoldOff.Name = "txtLockHoldOff";
            this.txtLockHoldOff.Size = new System.Drawing.Size(154, 20);
            this.txtLockHoldOff.TabIndex = 21;
            this.txtLockHoldOff.Text = "0";
            this.txtLockHoldOff.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblLockHoldoff
            // 
            this.lblLockHoldoff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLockHoldoff.AutoSize = true;
            this.lblLockHoldoff.ForeColor = System.Drawing.Color.DimGray;
            this.lblLockHoldoff.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblLockHoldoff.Location = new System.Drawing.Point(492, 53);
            this.lblLockHoldoff.Name = "lblLockHoldoff";
            this.lblLockHoldoff.Size = new System.Drawing.Size(73, 13);
            this.lblLockHoldoff.TabIndex = 20;
            this.lblLockHoldoff.Text = "Lock Hold Off";
            // 
            // txtIOTimeout
            // 
            this.txtIOTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIOTimeout.DecimalDigits = 0;
            this.txtIOTimeout.Location = new System.Drawing.Point(332, 70);
            this.txtIOTimeout.MaxLength = 0;
            this.txtIOTimeout.Name = "txtIOTimeout";
            this.txtIOTimeout.Size = new System.Drawing.Size(157, 20);
            this.txtIOTimeout.TabIndex = 19;
            this.txtIOTimeout.Text = "0";
            this.txtIOTimeout.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblIOTimeout
            // 
            this.lblIOTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblIOTimeout.AutoSize = true;
            this.lblIOTimeout.ForeColor = System.Drawing.Color.DimGray;
            this.lblIOTimeout.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblIOTimeout.Location = new System.Drawing.Point(329, 53);
            this.lblIOTimeout.Name = "lblIOTimeout";
            this.lblIOTimeout.Size = new System.Drawing.Size(81, 13);
            this.lblIOTimeout.TabIndex = 18;
            this.lblIOTimeout.Text = "I/O Timeout (s):";
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAddress.Location = new System.Drawing.Point(172, 70);
            this.txtAddress.MaxLength = 50;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(154, 20);
            this.txtAddress.TabIndex = 17;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.ForeColor = System.Drawing.Color.DimGray;
            this.lblAddress.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblAddress.Location = new System.Drawing.Point(169, 53);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(45, 13);
            this.lblAddress.TabIndex = 16;
            this.lblAddress.Text = "Address";
            // 
            // frmInstrumentUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(770, 384);
            this.ControlBox = false;
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmInstrumentUpdate";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.frmInstrumentCreate_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpFilter)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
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
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtDescription;
        internal System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panelFooter;
        private Janus.Windows.EditControls.UICheckBox chkLockInstrument;
        private Janus.Windows.EditControls.UICheckBox chkLockQueries;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtRetries;
        internal System.Windows.Forms.Label lblRetries;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtLockHoldOff;
        internal System.Windows.Forms.Label lblLockHoldoff;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtIOTimeout;
        internal System.Windows.Forms.Label lblIOTimeout;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtAddress;
        internal System.Windows.Forms.Label lblAddress;
    }
}