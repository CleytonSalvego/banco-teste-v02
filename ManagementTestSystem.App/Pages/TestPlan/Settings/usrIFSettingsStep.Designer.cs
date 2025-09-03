namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    partial class usrIFSettingsStep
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
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem1 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem2 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem4 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem5 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem6 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem7 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem8 = new Janus.Windows.EditControls.UIComboBoxItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(usrIFSettingsStep));
            this.txtDescription = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDelay = new Janus.Windows.GridEX.EditControls.NumericEditBox();
            this.lblDelay = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpSettings = new Janus.Windows.EditControls.UIGroupBox();
            this.grpConditional = new Janus.Windows.EditControls.UIGroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboEtapaComparador = new Janus.Windows.EditControls.UIComboBox();
            this.txtResultadoEsperado = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboConditionalFalse = new Janus.Windows.EditControls.UIComboBox();
            this.lblConditionalThen = new System.Windows.Forms.Label();
            this.cboConditionalTrue = new Janus.Windows.EditControls.UIComboBox();
            this.lblConditionalEquals = new System.Windows.Forms.Label();
            this.cboConditionalIF = new Janus.Windows.EditControls.UIComboBox();
            this.lblConditionalIF = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.grpSettings)).BeginInit();
            this.grpSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpConditional)).BeginInit();
            this.grpConditional.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.BackColor = System.Drawing.Color.White;
            this.txtDescription.Location = new System.Drawing.Point(9, 27);
            this.txtDescription.MaxLength = 50;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(335, 20);
            this.txtDescription.TabIndex = 1;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescription.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDescription.Location = new System.Drawing.Point(6, 10);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(58, 13);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "Descrição:";
            // 
            // txtDelay
            // 
            this.txtDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDelay.DecimalDigits = 0;
            this.txtDelay.Location = new System.Drawing.Point(350, 27);
            this.txtDelay.MaxLength = 0;
            this.txtDelay.Name = "txtDelay";
            this.txtDelay.Size = new System.Drawing.Size(79, 20);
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
            this.lblDelay.Location = new System.Drawing.Point(347, 10);
            this.lblDelay.Name = "lblDelay";
            this.lblDelay.Size = new System.Drawing.Size(51, 13);
            this.lblDelay.TabIndex = 2;
            this.lblDelay.Text = "Delay (s):";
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
            this.btnSave.Location = new System.Drawing.Point(3, 436);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(435, 30);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Atualizar";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // grpSettings
            // 
            this.grpSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSettings.BackColor = System.Drawing.Color.Transparent;
            this.grpSettings.Controls.Add(this.lblDescription);
            this.grpSettings.Controls.Add(this.txtDescription);
            this.grpSettings.Controls.Add(this.lblDelay);
            this.grpSettings.Controls.Add(this.txtDelay);
            this.grpSettings.Location = new System.Drawing.Point(3, 42);
            this.grpSettings.Name = "grpSettings";
            this.grpSettings.Size = new System.Drawing.Size(435, 61);
            this.grpSettings.TabIndex = 1;
            // 
            // grpConditional
            // 
            this.grpConditional.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpConditional.BackColor = System.Drawing.Color.Transparent;
            this.grpConditional.Controls.Add(this.label2);
            this.grpConditional.Controls.Add(this.cboEtapaComparador);
            this.grpConditional.Controls.Add(this.txtResultadoEsperado);
            this.grpConditional.Controls.Add(this.label1);
            this.grpConditional.Controls.Add(this.cboConditionalFalse);
            this.grpConditional.Controls.Add(this.lblConditionalThen);
            this.grpConditional.Controls.Add(this.cboConditionalTrue);
            this.grpConditional.Controls.Add(this.lblConditionalEquals);
            this.grpConditional.Controls.Add(this.cboConditionalIF);
            this.grpConditional.Controls.Add(this.lblConditionalIF);
            this.grpConditional.Location = new System.Drawing.Point(3, 109);
            this.grpConditional.Name = "grpConditional";
            this.grpConditional.Size = new System.Drawing.Size(435, 138);
            this.grpConditional.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(202, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Resultado Esperado:";
            // 
            // cboEtapaComparador
            // 
            this.cboEtapaComparador.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboEtapaComparador.AutoSize = false;
            uiComboBoxItem1.FormatStyle.Alpha = 0;
            uiComboBoxItem1.IsSeparator = false;
            uiComboBoxItem1.Text = "SIM";
            uiComboBoxItem1.Value = true;
            uiComboBoxItem2.FormatStyle.Alpha = 0;
            uiComboBoxItem2.IsSeparator = false;
            uiComboBoxItem2.Text = "NÃO";
            uiComboBoxItem2.Value = false;
            this.cboEtapaComparador.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem1,
            uiComboBoxItem2});
            this.cboEtapaComparador.Location = new System.Drawing.Point(9, 25);
            this.cboEtapaComparador.Name = "cboEtapaComparador";
            this.cboEtapaComparador.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboEtapaComparador.Size = new System.Drawing.Size(419, 20);
            this.cboEtapaComparador.TabIndex = 1;
            // 
            // txtResultadoEsperado
            // 
            this.txtResultadoEsperado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResultadoEsperado.BackColor = System.Drawing.Color.White;
            this.txtResultadoEsperado.Location = new System.Drawing.Point(205, 65);
            this.txtResultadoEsperado.MaxLength = 50;
            this.txtResultadoEsperado.Name = "txtResultadoEsperado";
            this.txtResultadoEsperado.Size = new System.Drawing.Size(223, 20);
            this.txtResultadoEsperado.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(6, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Etapa Comparador:";
            // 
            // cboConditionalFalse
            // 
            this.cboConditionalFalse.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboConditionalFalse.AutoSize = false;
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            uiComboBoxItem3.Text = "SIM";
            uiComboBoxItem3.Value = true;
            uiComboBoxItem4.FormatStyle.Alpha = 0;
            uiComboBoxItem4.IsSeparator = false;
            uiComboBoxItem4.Text = "NÃO";
            uiComboBoxItem4.Value = false;
            this.cboConditionalFalse.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem3,
            uiComboBoxItem4});
            this.cboConditionalFalse.Location = new System.Drawing.Point(205, 105);
            this.cboConditionalFalse.Name = "cboConditionalFalse";
            this.cboConditionalFalse.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboConditionalFalse.Size = new System.Drawing.Size(223, 20);
            this.cboConditionalFalse.TabIndex = 9;
            // 
            // lblConditionalThen
            // 
            this.lblConditionalThen.AutoSize = true;
            this.lblConditionalThen.ForeColor = System.Drawing.Color.DimGray;
            this.lblConditionalThen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblConditionalThen.Location = new System.Drawing.Point(202, 88);
            this.lblConditionalThen.Name = "lblConditionalThen";
            this.lblConditionalThen.Size = new System.Drawing.Size(35, 13);
            this.lblConditionalThen.TabIndex = 8;
            this.lblConditionalThen.Text = "Falso:";
            // 
            // cboConditionalTrue
            // 
            this.cboConditionalTrue.AutoSize = false;
            uiComboBoxItem5.FormatStyle.Alpha = 0;
            uiComboBoxItem5.IsSeparator = false;
            uiComboBoxItem5.Text = "SIM";
            uiComboBoxItem5.Value = true;
            uiComboBoxItem6.FormatStyle.Alpha = 0;
            uiComboBoxItem6.IsSeparator = false;
            uiComboBoxItem6.Text = "NÃO";
            uiComboBoxItem6.Value = false;
            this.cboConditionalTrue.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem5,
            uiComboBoxItem6});
            this.cboConditionalTrue.Location = new System.Drawing.Point(9, 105);
            this.cboConditionalTrue.Name = "cboConditionalTrue";
            this.cboConditionalTrue.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboConditionalTrue.Size = new System.Drawing.Size(190, 20);
            this.cboConditionalTrue.TabIndex = 7;
            // 
            // lblConditionalEquals
            // 
            this.lblConditionalEquals.AutoSize = true;
            this.lblConditionalEquals.ForeColor = System.Drawing.Color.DimGray;
            this.lblConditionalEquals.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblConditionalEquals.Location = new System.Drawing.Point(6, 88);
            this.lblConditionalEquals.Name = "lblConditionalEquals";
            this.lblConditionalEquals.Size = new System.Drawing.Size(61, 13);
            this.lblConditionalEquals.TabIndex = 6;
            this.lblConditionalEquals.Text = "Verdadeiro:";
            // 
            // cboConditionalIF
            // 
            this.cboConditionalIF.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboConditionalIF.AutoSize = false;
            uiComboBoxItem7.FormatStyle.Alpha = 0;
            uiComboBoxItem7.IsSeparator = false;
            uiComboBoxItem7.Text = "SIM";
            uiComboBoxItem7.Value = true;
            uiComboBoxItem8.FormatStyle.Alpha = 0;
            uiComboBoxItem8.IsSeparator = false;
            uiComboBoxItem8.Text = "NÃO";
            uiComboBoxItem8.Value = false;
            this.cboConditionalIF.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem7,
            uiComboBoxItem8});
            this.cboConditionalIF.Location = new System.Drawing.Point(9, 65);
            this.cboConditionalIF.Name = "cboConditionalIF";
            this.cboConditionalIF.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboConditionalIF.Size = new System.Drawing.Size(190, 20);
            this.cboConditionalIF.TabIndex = 3;
            // 
            // lblConditionalIF
            // 
            this.lblConditionalIF.AutoSize = true;
            this.lblConditionalIF.ForeColor = System.Drawing.Color.DimGray;
            this.lblConditionalIF.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblConditionalIF.Location = new System.Drawing.Point(6, 48);
            this.lblConditionalIF.Name = "lblConditionalIF";
            this.lblConditionalIF.Size = new System.Drawing.Size(62, 13);
            this.lblConditionalIF.TabIndex = 2;
            this.lblConditionalIF.Text = "Conditional:";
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
            this.panel3.Size = new System.Drawing.Size(435, 33);
            this.panel3.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Configuração - IF";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(409, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(19, 19);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // usrIFSettingsStep
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.grpConditional);
            this.Controls.Add(this.grpSettings);
            this.Controls.Add(this.btnSave);
            this.Name = "usrIFSettingsStep";
            this.Size = new System.Drawing.Size(441, 469);
            this.Load += new System.EventHandler(this.usrDelaySettingsStep_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpSettings)).EndInit();
            this.grpSettings.ResumeLayout(false);
            this.grpSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpConditional)).EndInit();
            this.grpConditional.ResumeLayout(false);
            this.grpConditional.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtDescription;
        internal System.Windows.Forms.Label lblDescription;
        internal Janus.Windows.GridEX.EditControls.NumericEditBox txtDelay;
        internal System.Windows.Forms.Label lblDelay;
        private System.Windows.Forms.Button btnSave;
        private Janus.Windows.EditControls.UIGroupBox grpSettings;
        private Janus.Windows.EditControls.UIGroupBox grpConditional;
        internal Janus.Windows.EditControls.UIComboBox cboConditionalTrue;
        internal System.Windows.Forms.Label lblConditionalEquals;
        internal Janus.Windows.EditControls.UIComboBox cboConditionalIF;
        internal System.Windows.Forms.Label lblConditionalIF;
        internal Janus.Windows.EditControls.UIComboBox cboConditionalFalse;
        internal System.Windows.Forms.Label lblConditionalThen;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        internal Janus.Windows.EditControls.UIComboBox cboEtapaComparador;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label2;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtResultadoEsperado;
    }
}
