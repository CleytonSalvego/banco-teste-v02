namespace ManagementTestSystem.App.Pages.TestPlan.Settings
{
    partial class usrPythonSettingsStep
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(usrPythonSettingsStep));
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
            this.txtLocalScript = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblLocalScript = new System.Windows.Forms.Label();
            this.btnLocalScript = new System.Windows.Forms.Button();
            this.txtArgumentoScript = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblArgumentoScript = new System.Windows.Forms.Label();
            this.txtExecutavel = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblExecutavel = new System.Windows.Forms.Label();
            this.txtVariavel = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblVariavel = new System.Windows.Forms.Label();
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
            this.txtDescription.Size = new System.Drawing.Size(200, 20);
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
            this.txtDelay.Location = new System.Drawing.Point(350, 56);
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
            this.lblDelay.Location = new System.Drawing.Point(347, 39);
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
            uiComboBoxItem1.FormatStyle.Alpha = 0;
            uiComboBoxItem1.IsSeparator = false;
            uiComboBoxItem1.Text = "SIM";
            uiComboBoxItem1.Value = true;
            uiComboBoxItem2.FormatStyle.Alpha = 0;
            uiComboBoxItem2.IsSeparator = false;
            uiComboBoxItem2.Text = "NÃO";
            uiComboBoxItem2.Value = false;
            this.cboConditionalParent.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem1,
            uiComboBoxItem2});
            this.cboConditionalParent.Location = new System.Drawing.Point(3, 96);
            this.cboConditionalParent.Name = "cboConditionalParent";
            this.cboConditionalParent.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
            this.cboConditionalParent.Size = new System.Drawing.Size(440, 20);
            this.cboConditionalParent.TabIndex = 8;
            // 
            // lblParent
            // 
            this.lblParent.AutoSize = true;
            this.lblParent.ForeColor = System.Drawing.Color.DimGray;
            this.lblParent.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblParent.Location = new System.Drawing.Point(0, 79);
            this.lblParent.Name = "lblParent";
            this.lblParent.Size = new System.Drawing.Size(56, 13);
            this.lblParent.TabIndex = 7;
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
            this.btnSave.Location = new System.Drawing.Point(3, 253);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(440, 30);
            this.btnSave.TabIndex = 18;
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
            this.panel3.Size = new System.Drawing.Size(440, 33);
            this.panel3.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Configuração- Script Python";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(424, 5);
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
            // txtLocalScript
            // 
            this.txtLocalScript.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLocalScript.BackColor = System.Drawing.Color.White;
            this.txtLocalScript.Location = new System.Drawing.Point(3, 140);
            this.txtLocalScript.MaxLength = 50;
            this.txtLocalScript.Name = "txtLocalScript";
            this.txtLocalScript.Size = new System.Drawing.Size(417, 20);
            this.txtLocalScript.TabIndex = 10;
            // 
            // lblLocalScript
            // 
            this.lblLocalScript.AutoSize = true;
            this.lblLocalScript.ForeColor = System.Drawing.Color.DimGray;
            this.lblLocalScript.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblLocalScript.Location = new System.Drawing.Point(0, 123);
            this.lblLocalScript.Name = "lblLocalScript";
            this.lblLocalScript.Size = new System.Drawing.Size(66, 13);
            this.lblLocalScript.TabIndex = 9;
            this.lblLocalScript.Text = "Local Script:";
            // 
            // btnLocalScript
            // 
            this.btnLocalScript.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLocalScript.BackColor = System.Drawing.Color.Gainsboro;
            this.btnLocalScript.FlatAppearance.BorderSize = 0;
            this.btnLocalScript.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocalScript.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLocalScript.ForeColor = System.Drawing.Color.DimGray;
            this.btnLocalScript.Location = new System.Drawing.Point(416, 140);
            this.btnLocalScript.Name = "btnLocalScript";
            this.btnLocalScript.Size = new System.Drawing.Size(27, 20);
            this.btnLocalScript.TabIndex = 11;
            this.btnLocalScript.Text = "...";
            this.btnLocalScript.UseVisualStyleBackColor = false;
            this.btnLocalScript.Click += new System.EventHandler(this.btnLocalScript_Click);
            // 
            // txtArgumentoScript
            // 
            this.txtArgumentoScript.BackColor = System.Drawing.Color.White;
            this.txtArgumentoScript.Location = new System.Drawing.Point(3, 180);
            this.txtArgumentoScript.MaxLength = 50;
            this.txtArgumentoScript.Name = "txtArgumentoScript";
            this.txtArgumentoScript.Size = new System.Drawing.Size(193, 20);
            this.txtArgumentoScript.TabIndex = 13;
            // 
            // lblArgumentoScript
            // 
            this.lblArgumentoScript.AutoSize = true;
            this.lblArgumentoScript.ForeColor = System.Drawing.Color.DimGray;
            this.lblArgumentoScript.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblArgumentoScript.Location = new System.Drawing.Point(0, 163);
            this.lblArgumentoScript.Name = "lblArgumentoScript";
            this.lblArgumentoScript.Size = new System.Drawing.Size(96, 13);
            this.lblArgumentoScript.TabIndex = 12;
            this.lblArgumentoScript.Text = "Argumentos Script:";
            // 
            // txtExecutavel
            // 
            this.txtExecutavel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExecutavel.BackColor = System.Drawing.Color.White;
            this.txtExecutavel.Location = new System.Drawing.Point(202, 180);
            this.txtExecutavel.MaxLength = 50;
            this.txtExecutavel.Name = "txtExecutavel";
            this.txtExecutavel.Size = new System.Drawing.Size(241, 20);
            this.txtExecutavel.TabIndex = 15;
            // 
            // lblExecutavel
            // 
            this.lblExecutavel.AutoSize = true;
            this.lblExecutavel.ForeColor = System.Drawing.Color.DimGray;
            this.lblExecutavel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblExecutavel.Location = new System.Drawing.Point(199, 163);
            this.lblExecutavel.Name = "lblExecutavel";
            this.lblExecutavel.Size = new System.Drawing.Size(63, 13);
            this.lblExecutavel.TabIndex = 14;
            this.lblExecutavel.Text = "Executável:";
            // 
            // txtVariavel
            // 
            this.txtVariavel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVariavel.BackColor = System.Drawing.Color.White;
            this.txtVariavel.Location = new System.Drawing.Point(3, 220);
            this.txtVariavel.MaxLength = 50;
            this.txtVariavel.Name = "txtVariavel";
            this.txtVariavel.Size = new System.Drawing.Size(440, 20);
            this.txtVariavel.TabIndex = 17;
            // 
            // lblVariavel
            // 
            this.lblVariavel.AutoSize = true;
            this.lblVariavel.ForeColor = System.Drawing.Color.DimGray;
            this.lblVariavel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblVariavel.Location = new System.Drawing.Point(0, 203);
            this.lblVariavel.Name = "lblVariavel";
            this.lblVariavel.Size = new System.Drawing.Size(48, 13);
            this.lblVariavel.TabIndex = 16;
            this.lblVariavel.Text = "Variável:";
            // 
            // usrPythonSettingsStep
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.txtVariavel);
            this.Controls.Add(this.lblVariavel);
            this.Controls.Add(this.txtExecutavel);
            this.Controls.Add(this.lblExecutavel);
            this.Controls.Add(this.txtArgumentoScript);
            this.Controls.Add(this.lblArgumentoScript);
            this.Controls.Add(this.btnLocalScript);
            this.Controls.Add(this.txtLocalScript);
            this.Controls.Add(this.lblLocalScript);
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
            this.Name = "usrPythonSettingsStep";
            this.Size = new System.Drawing.Size(449, 286);
            this.Load += new System.EventHandler(this.usrPythonSettingsStep_Load);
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
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtLocalScript;
        internal System.Windows.Forms.Label lblLocalScript;
        private System.Windows.Forms.Button btnLocalScript;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtArgumentoScript;
        internal System.Windows.Forms.Label lblArgumentoScript;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtExecutavel;
        internal System.Windows.Forms.Label lblExecutavel;
        internal Janus.Windows.GridEX.EditControls.MaskedEditBox txtVariavel;
        internal System.Windows.Forms.Label lblVariavel;
    }
}
