namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    partial class usrLoopSettingsStep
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
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem4 = new Janus.Windows.EditControls.UIComboBoxItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(usrLoopSettingsStep));
            this.txtDescription = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDelay = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblDelay = new System.Windows.Forms.Label();
            this.cboConditionalParent = new Janus.Windows.EditControls.UIComboBox();
            this.lblParent = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtNome = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNumeroVezes = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblNumeroVezes = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.BackColor = System.Drawing.Color.White;
            this.txtDescription.Location = new System.Drawing.Point(144, 56);
            this.txtDescription.MaxLength = 50;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(190, 20);
            this.txtDescription.TabIndex = 4;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescription.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDescription.Location = new System.Drawing.Point(141, 39);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(58, 13);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "Descrição:";
            // 
            // txtDelay
            // 
            this.txtDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDelay.DecimalDigits = 0;
            this.txtDelay.Location = new System.Drawing.Point(340, 56);
            this.txtDelay.MaxLength = 0;
            this.txtDelay.Name = "txtDelay";
            this.txtDelay.Size = new System.Drawing.Size(93, 20);
            this.txtDelay.TabIndex = 6;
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
            this.lblDelay.Location = new System.Drawing.Point(337, 39);
            this.lblDelay.Name = "lblDelay";
            this.lblDelay.Size = new System.Drawing.Size(51, 13);
            this.lblDelay.TabIndex = 5;
            this.lblDelay.Text = "Delay (s):";
            // 
            // cboConditionalParent
            // 
            this.cboConditionalParent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboConditionalParent.AutoSize = false;
            this.cboConditionalParent.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            uiComboBoxItem3.Text = "SIM";
            uiComboBoxItem3.Value = true;
            uiComboBoxItem4.FormatStyle.Alpha = 0;
            uiComboBoxItem4.IsSeparator = false;
            uiComboBoxItem4.Text = "NÃO";
            uiComboBoxItem4.Value = false;
            this.cboConditionalParent.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem3,
            uiComboBoxItem4});
            this.cboConditionalParent.Location = new System.Drawing.Point(144, 96);
            this.cboConditionalParent.Name = "cboConditionalParent";
            this.cboConditionalParent.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboConditionalParent.Size = new System.Drawing.Size(289, 20);
            this.cboConditionalParent.TabIndex = 10;
            // 
            // lblParent
            // 
            this.lblParent.AutoSize = true;
            this.lblParent.ForeColor = System.Drawing.Color.DimGray;
            this.lblParent.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblParent.Location = new System.Drawing.Point(141, 79);
            this.lblParent.Name = "lblParent";
            this.lblParent.Size = new System.Drawing.Size(56, 13);
            this.lblParent.TabIndex = 9;
            this.lblParent.Text = "Etapa Pai:";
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
            this.btnSave.Location = new System.Drawing.Point(3, 156);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(430, 30);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Atualizar";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.panel3.Size = new System.Drawing.Size(430, 33);
            this.panel3.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Configuração- Loop";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(404, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(19, 19);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtNome
            // 
            this.txtNome.BackColor = System.Drawing.Color.White;
            this.txtNome.Location = new System.Drawing.Point(3, 56);
            this.txtNome.MaxLength = 50;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(135, 20);
            this.txtNome.TabIndex = 2;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.ForeColor = System.Drawing.Color.DimGray;
            this.lblNome.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblNome.Location = new System.Drawing.Point(0, 39);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(38, 13);
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "Nome:";
            // 
            // txtNumeroVezes
            // 
            this.txtNumeroVezes.DecimalDigits = 0;
            this.txtNumeroVezes.Location = new System.Drawing.Point(3, 96);
            this.txtNumeroVezes.MaxLength = 0;
            this.txtNumeroVezes.Name = "txtNumeroVezes";
            this.txtNumeroVezes.Size = new System.Drawing.Size(135, 20);
            this.txtNumeroVezes.TabIndex = 8;
            this.txtNumeroVezes.Text = "0";
            this.txtNumeroVezes.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblNumeroVezes
            // 
            this.lblNumeroVezes.AutoSize = true;
            this.lblNumeroVezes.ForeColor = System.Drawing.Color.DimGray;
            this.lblNumeroVezes.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblNumeroVezes.Location = new System.Drawing.Point(0, 79);
            this.lblNumeroVezes.Name = "lblNumeroVezes";
            this.lblNumeroVezes.Size = new System.Drawing.Size(51, 13);
            this.lblNumeroVezes.TabIndex = 7;
            this.lblNumeroVezes.Text = "N° Vezes";
            // 
            // usrLoopSettingsStep
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.txtNumeroVezes);
            this.Controls.Add(this.lblNumeroVezes);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cboConditionalParent);
            this.Controls.Add(this.lblParent);
            this.Controls.Add(this.txtDelay);
            this.Controls.Add(this.lblDelay);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Name = "usrLoopSettingsStep";
            this.Size = new System.Drawing.Size(436, 189);
            this.Load += new System.EventHandler(this.usrLoopSettingsStep_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtDescription;
        internal System.Windows.Forms.Label lblDescription;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtDelay;
        internal System.Windows.Forms.Label lblDelay;
        internal Janus.Windows.EditControls.UIComboBox cboConditionalParent;
        internal System.Windows.Forms.Label lblParent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtNome;
        internal System.Windows.Forms.Label lblNome;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtNumeroVezes;
        internal System.Windows.Forms.Label lblNumeroVezes;
    }
}
