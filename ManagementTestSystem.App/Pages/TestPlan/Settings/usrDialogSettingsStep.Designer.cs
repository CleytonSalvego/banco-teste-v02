namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    partial class usrDialogSettingsStep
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
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem9 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem10 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem11 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem12 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem13 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem14 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem15 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem16 = new Janus.Windows.EditControls.UIComboBoxItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(usrDialogSettingsStep));
            this.txtName = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtDelay = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblDelay = new System.Windows.Forms.Label();
            this.cboConditionalParent = new Janus.Windows.EditControls.UIComboBox();
            this.lblParent = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtTitle = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtMessage = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.cboIfYesOk = new Janus.Windows.EditControls.UIComboBox();
            this.lblIfYesOk = new System.Windows.Forms.Label();
            this.cboIfNoCancel = new Janus.Windows.EditControls.UIComboBox();
            this.lblIfNoCancel = new System.Windows.Forms.Label();
            this.txtTimeout = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.cboButtonType = new Janus.Windows.EditControls.UIComboBox();
            this.lblButtonType = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtName.Location = new System.Drawing.Point(3, 56);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(312, 20);
            this.txtName.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.DimGray;
            this.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblName.Location = new System.Drawing.Point(0, 39);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // txtDelay
            // 
            this.txtDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDelay.DecimalDigits = 0;
            this.txtDelay.Location = new System.Drawing.Point(321, 56);
            this.txtDelay.MaxLength = 0;
            this.txtDelay.Name = "txtDelay";
            this.txtDelay.Size = new System.Drawing.Size(67, 20);
            this.txtDelay.TabIndex = 3;
            this.txtDelay.Text = "0";
            this.txtDelay.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDelay
            // 
            this.lblDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDelay.AutoSize = true;
            this.lblDelay.ForeColor = System.Drawing.Color.DimGray;
            this.lblDelay.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDelay.Location = new System.Drawing.Point(318, 39);
            this.lblDelay.Name = "lblDelay";
            this.lblDelay.Size = new System.Drawing.Size(51, 13);
            this.lblDelay.TabIndex = 2;
            this.lblDelay.Text = "Delay (s):";
            // 
            // cboConditionalParent
            // 
            this.cboConditionalParent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboConditionalParent.AutoSize = false;
            this.cboConditionalParent.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem9.FormatStyle.Alpha = 0;
            uiComboBoxItem9.IsSeparator = false;
            uiComboBoxItem9.Text = "SIM";
            uiComboBoxItem9.Value = true;
            uiComboBoxItem10.FormatStyle.Alpha = 0;
            uiComboBoxItem10.IsSeparator = false;
            uiComboBoxItem10.Text = "NÃO";
            uiComboBoxItem10.Value = false;
            this.cboConditionalParent.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem9,
            uiComboBoxItem10});
            this.cboConditionalParent.Location = new System.Drawing.Point(3, 96);
            this.cboConditionalParent.Name = "cboConditionalParent";
            this.cboConditionalParent.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboConditionalParent.Size = new System.Drawing.Size(458, 20);
            this.cboConditionalParent.TabIndex = 7;
            // 
            // lblParent
            // 
            this.lblParent.AutoSize = true;
            this.lblParent.ForeColor = System.Drawing.Color.DimGray;
            this.lblParent.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblParent.Location = new System.Drawing.Point(0, 79);
            this.lblParent.Name = "lblParent";
            this.lblParent.Size = new System.Drawing.Size(41, 13);
            this.lblParent.TabIndex = 6;
            this.lblParent.Text = "Parent:";
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.DimGray;
            this.btnSave.Location = new System.Drawing.Point(3, 284);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(458, 30);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtTitle
            // 
            this.txtTitle.BackColor = System.Drawing.Color.White;
            this.txtTitle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTitle.Location = new System.Drawing.Point(3, 138);
            this.txtTitle.MaxLength = 50;
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(135, 20);
            this.txtTitle.TabIndex = 9;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitle.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTitle.Location = new System.Drawing.Point(0, 121);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(30, 13);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Title:";
            // 
            // txtMessage
            // 
            this.txtMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMessage.BackColor = System.Drawing.Color.White;
            this.txtMessage.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMessage.Location = new System.Drawing.Point(144, 138);
            this.txtMessage.MaxLength = 50;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(317, 20);
            this.txtMessage.TabIndex = 11;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.ForeColor = System.Drawing.Color.DimGray;
            this.lblMessage.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblMessage.Location = new System.Drawing.Point(141, 121);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(53, 13);
            this.lblMessage.TabIndex = 10;
            this.lblMessage.Text = "Message:";
            // 
            // cboIfYesOk
            // 
            this.cboIfYesOk.AutoSize = false;
            this.cboIfYesOk.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem11.FormatStyle.Alpha = 0;
            uiComboBoxItem11.IsSeparator = false;
            uiComboBoxItem11.Text = "SIM";
            uiComboBoxItem11.Value = true;
            uiComboBoxItem12.FormatStyle.Alpha = 0;
            uiComboBoxItem12.IsSeparator = false;
            uiComboBoxItem12.Text = "NÃO";
            uiComboBoxItem12.Value = false;
            this.cboIfYesOk.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem11,
            uiComboBoxItem12});
            this.cboIfYesOk.Location = new System.Drawing.Point(144, 179);
            this.cboIfYesOk.Name = "cboIfYesOk";
            this.cboIfYesOk.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboIfYesOk.Size = new System.Drawing.Size(140, 20);
            this.cboIfYesOk.TabIndex = 15;
            // 
            // lblIfYesOk
            // 
            this.lblIfYesOk.AutoSize = true;
            this.lblIfYesOk.ForeColor = System.Drawing.Color.DimGray;
            this.lblIfYesOk.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblIfYesOk.Location = new System.Drawing.Point(141, 162);
            this.lblIfYesOk.Name = "lblIfYesOk";
            this.lblIfYesOk.Size = new System.Drawing.Size(56, 13);
            this.lblIfYesOk.TabIndex = 14;
            this.lblIfYesOk.Text = "If Yes/Ok:";
            // 
            // cboIfNoCancel
            // 
            this.cboIfNoCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboIfNoCancel.AutoSize = false;
            this.cboIfNoCancel.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem13.FormatStyle.Alpha = 0;
            uiComboBoxItem13.IsSeparator = false;
            uiComboBoxItem13.Text = "SIM";
            uiComboBoxItem13.Value = true;
            uiComboBoxItem14.FormatStyle.Alpha = 0;
            uiComboBoxItem14.IsSeparator = false;
            uiComboBoxItem14.Text = "NÃO";
            uiComboBoxItem14.Value = false;
            this.cboIfNoCancel.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem13,
            uiComboBoxItem14});
            this.cboIfNoCancel.Location = new System.Drawing.Point(290, 179);
            this.cboIfNoCancel.Name = "cboIfNoCancel";
            this.cboIfNoCancel.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboIfNoCancel.Size = new System.Drawing.Size(171, 20);
            this.cboIfNoCancel.TabIndex = 17;
            // 
            // lblIfNoCancel
            // 
            this.lblIfNoCancel.AutoSize = true;
            this.lblIfNoCancel.ForeColor = System.Drawing.Color.DimGray;
            this.lblIfNoCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblIfNoCancel.Location = new System.Drawing.Point(287, 162);
            this.lblIfNoCancel.Name = "lblIfNoCancel";
            this.lblIfNoCancel.Size = new System.Drawing.Size(71, 13);
            this.lblIfNoCancel.TabIndex = 16;
            this.lblIfNoCancel.Text = "If No/Cancel:";
            // 
            // txtTimeout
            // 
            this.txtTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimeout.DecimalDigits = 0;
            this.txtTimeout.Location = new System.Drawing.Point(394, 56);
            this.txtTimeout.MaxLength = 0;
            this.txtTimeout.Name = "txtTimeout";
            this.txtTimeout.Size = new System.Drawing.Size(67, 20);
            this.txtTimeout.TabIndex = 5;
            this.txtTimeout.Text = "0";
            this.txtTimeout.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTimeout
            // 
            this.lblTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.ForeColor = System.Drawing.Color.DimGray;
            this.lblTimeout.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTimeout.Location = new System.Drawing.Point(391, 39);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new System.Drawing.Size(62, 13);
            this.lblTimeout.TabIndex = 4;
            this.lblTimeout.Text = "Timeout (s):";
            // 
            // cboButtonType
            // 
            this.cboButtonType.AutoSize = false;
            this.cboButtonType.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem15.FormatStyle.Alpha = 0;
            uiComboBoxItem15.IsSeparator = false;
            uiComboBoxItem15.Text = "SIM";
            uiComboBoxItem15.Value = true;
            uiComboBoxItem16.FormatStyle.Alpha = 0;
            uiComboBoxItem16.IsSeparator = false;
            uiComboBoxItem16.Text = "NÃO";
            uiComboBoxItem16.Value = false;
            this.cboButtonType.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem15,
            uiComboBoxItem16});
            this.cboButtonType.Location = new System.Drawing.Point(3, 179);
            this.cboButtonType.Name = "cboButtonType";
            this.cboButtonType.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboButtonType.Size = new System.Drawing.Size(135, 20);
            this.cboButtonType.TabIndex = 13;
            // 
            // lblButtonType
            // 
            this.lblButtonType.AutoSize = true;
            this.lblButtonType.ForeColor = System.Drawing.Color.DimGray;
            this.lblButtonType.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblButtonType.Location = new System.Drawing.Point(0, 162);
            this.lblButtonType.Name = "lblButtonType";
            this.lblButtonType.Size = new System.Drawing.Size(68, 13);
            this.lblButtonType.TabIndex = 12;
            this.lblButtonType.Text = "Button Type:";
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.SystemColors.Control;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(458, 33);
            this.panel3.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Step Settings - Dialog";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(432, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(19, 19);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // usrDialogSettingsStep
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.cboButtonType);
            this.Controls.Add(this.lblButtonType);
            this.Controls.Add(this.txtTimeout);
            this.Controls.Add(this.lblTimeout);
            this.Controls.Add(this.cboIfNoCancel);
            this.Controls.Add(this.lblIfNoCancel);
            this.Controls.Add(this.cboIfYesOk);
            this.Controls.Add(this.lblIfYesOk);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cboConditionalParent);
            this.Controls.Add(this.lblParent);
            this.Controls.Add(this.txtDelay);
            this.Controls.Add(this.lblDelay);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "usrDialogSettingsStep";
            this.Size = new System.Drawing.Size(464, 317);
            this.Load += new System.EventHandler(this.usrDelaySettingsStep_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtName;
        internal System.Windows.Forms.Label lblName;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtDelay;
        internal System.Windows.Forms.Label lblDelay;
        internal Janus.Windows.EditControls.UIComboBox cboConditionalParent;
        internal System.Windows.Forms.Label lblParent;
        private System.Windows.Forms.Button btnSave;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtTitle;
        internal System.Windows.Forms.Label lblTitle;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtMessage;
        internal System.Windows.Forms.Label lblMessage;
        internal Janus.Windows.EditControls.UIComboBox cboIfYesOk;
        internal System.Windows.Forms.Label lblIfYesOk;
        internal Janus.Windows.EditControls.UIComboBox cboIfNoCancel;
        internal System.Windows.Forms.Label lblIfNoCancel;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtTimeout;
        internal System.Windows.Forms.Label lblTimeout;
        internal Janus.Windows.EditControls.UIComboBox cboButtonType;
        internal System.Windows.Forms.Label lblButtonType;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
