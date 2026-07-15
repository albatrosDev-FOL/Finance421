namespace IntegraMenuUserC
{
    partial class frmConfig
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
            this.lblIMRAIR = new uscLabel();
            this.lblkProccess = new uscLabel();
            this.lblFailProcess = new uscLabel();
            this.txtAIR = new System.Windows.Forms.TextBox();
            this.txtOKProcess = new System.Windows.Forms.TextBox();
            this.txtFailProcess = new System.Windows.Forms.TextBox();
            this.btnAIR = new System.Windows.Forms.Button();
            this.btnFailProcess = new System.Windows.Forms.Button();
            this.btnOkProcess = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.folderBrowserDialogAIR = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkNotifications = new System.Windows.Forms.CheckBox();
            this.label1 = new uscLabel();
            this.tbcAIR_UIR = new System.Windows.Forms.TabControl();
            this.tbpAIR = new System.Windows.Forms.TabPage();
            this.tbpUIR = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkIsSabreProcess = new System.Windows.Forms.CheckBox();
            this.label2 = new uscLabel();
            this.label3 = new uscLabel();
            this.label4 = new uscLabel();
            this.txtUIR = new System.Windows.Forms.TextBox();
            this.btnUIROkProcess = new System.Windows.Forms.Button();
            this.txtUIROKProcess = new System.Windows.Forms.TextBox();
            this.btnUIRFailProcess = new System.Windows.Forms.Button();
            this.txtUIRFailProcess = new System.Windows.Forms.TextBox();
            this.btnUIR = new System.Windows.Forms.Button();
            this.tbpKIU = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label6 = new uscLabel();
            this.label7 = new uscLabel();
            this.label8 = new uscLabel();
            this.txtKIU = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtKIUProcess = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.txtKIUFailProcess = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.label5 = new uscLabel();
            this.cmbCountry = new System.Windows.Forms.ComboBox();
            this.cboListTravelAgencyBranches = new System.Windows.Forms.ComboBox();
            this.groupBox2.SuspendLayout();
            this.tbcAIR_UIR.SuspendLayout();
            this.tbpAIR.SuspendLayout();
            this.tbpUIR.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tbpKIU.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblIMRAIR
            // 
            this.lblIMRAIR.Location = new System.Drawing.Point(6, 16);
            this.lblIMRAIR.Name = "lblIMRAIR";
            this.lblIMRAIR.Size = new System.Drawing.Size(160, 13);
            this.lblIMRAIR.TabIndex = 11;
            this.lblIMRAIR.Text = "Ubicación Archivos:";
            // 
            // lblkProccess
            // 
            this.lblkProccess.Location = new System.Drawing.Point(6, 43);
            this.lblkProccess.Name = "lblkProccess";
            this.lblkProccess.Size = new System.Drawing.Size(160, 13);
            this.lblkProccess.TabIndex = 10;
            this.lblkProccess.Text = "Ubicación archivos procesados:";
            // 
            // lblFailProcess
            // 
            this.lblFailProcess.Location = new System.Drawing.Point(6, 68);
            this.lblFailProcess.Name = "lblFailProcess";
            this.lblFailProcess.Size = new System.Drawing.Size(160, 13);
            this.lblFailProcess.TabIndex = 9;
            this.lblFailProcess.Text = "Ubicación archivos fallidos:";
            this.lblFailProcess.Visible = false;
            // 
            // txtAIR
            // 
            this.txtAIR.Location = new System.Drawing.Point(172, 13);
            this.txtAIR.Name = "txtAIR";
            this.txtAIR.Size = new System.Drawing.Size(434, 20);
            this.txtAIR.TabIndex = 7;
            // 
            // txtOKProcess
            // 
            this.txtOKProcess.Location = new System.Drawing.Point(172, 39);
            this.txtOKProcess.Name = "txtOKProcess";
            this.txtOKProcess.Size = new System.Drawing.Size(434, 20);
            this.txtOKProcess.TabIndex = 6;
            this.txtOKProcess.TextChanged += new System.EventHandler(this.txtOKProcess_TextChanged);
            // 
            // txtFailProcess
            // 
            this.txtFailProcess.Location = new System.Drawing.Point(172, 65);
            this.txtFailProcess.Name = "txtFailProcess";
            this.txtFailProcess.Size = new System.Drawing.Size(434, 20);
            this.txtFailProcess.TabIndex = 5;
            this.txtFailProcess.Visible = false;
            // 
            // btnAIR
            // 
            this.btnAIR.Location = new System.Drawing.Point(612, 11);
            this.btnAIR.Name = "btnAIR";
            this.btnAIR.Size = new System.Drawing.Size(24, 23);
            this.btnAIR.TabIndex = 4;
            this.btnAIR.Text = "...";
            this.btnAIR.UseVisualStyleBackColor = true;
            this.btnAIR.Click += new System.EventHandler(this.btnAIR_Click);
            // 
            // btnFailProcess
            // 
            this.btnFailProcess.Location = new System.Drawing.Point(612, 63);
            this.btnFailProcess.Name = "btnFailProcess";
            this.btnFailProcess.Size = new System.Drawing.Size(24, 23);
            this.btnFailProcess.TabIndex = 3;
            this.btnFailProcess.Text = "...";
            this.btnFailProcess.UseVisualStyleBackColor = true;
            this.btnFailProcess.Visible = false;
            this.btnFailProcess.Click += new System.EventHandler(this.btnFailProcess_Click);
            // 
            // btnOkProcess
            // 
            this.btnOkProcess.Location = new System.Drawing.Point(612, 38);
            this.btnOkProcess.Name = "btnOkProcess";
            this.btnOkProcess.Size = new System.Drawing.Size(24, 23);
            this.btnOkProcess.TabIndex = 2;
            this.btnOkProcess.Text = "...";
            this.btnOkProcess.UseVisualStyleBackColor = true;
            this.btnOkProcess.Click += new System.EventHandler(this.btnOkProcess_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(527, 218);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Cerrar";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(608, 218);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Guardar";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblIMRAIR);
            this.groupBox2.Controls.Add(this.lblkProccess);
            this.groupBox2.Controls.Add(this.lblFailProcess);
            this.groupBox2.Controls.Add(this.txtAIR);
            this.groupBox2.Controls.Add(this.btnOkProcess);
            this.groupBox2.Controls.Add(this.txtOKProcess);
            this.groupBox2.Controls.Add(this.btnFailProcess);
            this.groupBox2.Controls.Add(this.txtFailProcess);
            this.groupBox2.Controls.Add(this.btnAIR);
            this.groupBox2.Location = new System.Drawing.Point(10, 18);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(651, 101);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Configuración ";
            // 
            // chkNotifications
            // 
            this.chkNotifications.AutoSize = true;
            this.chkNotifications.Location = new System.Drawing.Point(31, 208);
            this.chkNotifications.Name = "chkNotifications";
            this.chkNotifications.Size = new System.Drawing.Size(131, 17);
            this.chkNotifications.TabIndex = 14;
            this.chkNotifications.Text = "Mostrar Notificaciones";
            this.chkNotifications.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Id de Sucursal:";
            // 
            // tbcAIR_UIR
            // 
            this.tbcAIR_UIR.Controls.Add(this.tbpAIR);
            this.tbcAIR_UIR.Controls.Add(this.tbpUIR);
            this.tbcAIR_UIR.Controls.Add(this.tbpKIU);
            this.tbcAIR_UIR.Location = new System.Drawing.Point(12, 12);
            this.tbcAIR_UIR.Name = "tbcAIR_UIR";
            this.tbcAIR_UIR.SelectedIndex = 0;
            this.tbcAIR_UIR.Size = new System.Drawing.Size(675, 162);
            this.tbcAIR_UIR.TabIndex = 21;
            // 
            // tbpAIR
            // 
            this.tbpAIR.BackColor = System.Drawing.SystemColors.Control;
            this.tbpAIR.Controls.Add(this.groupBox2);
            this.tbpAIR.Location = new System.Drawing.Point(4, 22);
            this.tbpAIR.Name = "tbpAIR";
            this.tbpAIR.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAIR.Size = new System.Drawing.Size(667, 136);
            this.tbpAIR.TabIndex = 0;
            this.tbpAIR.Text = "AIR [Amadeus]";
            // 
            // tbpUIR
            // 
            this.tbpUIR.BackColor = System.Drawing.SystemColors.Control;
            this.tbpUIR.Controls.Add(this.groupBox1);
            this.tbpUIR.Location = new System.Drawing.Point(4, 22);
            this.tbpUIR.Name = "tbpUIR";
            this.tbpUIR.Padding = new System.Windows.Forms.Padding(3);
            this.tbpUIR.Size = new System.Drawing.Size(667, 136);
            this.tbpUIR.TabIndex = 1;
            this.tbpUIR.Text = "UIR [Sabre]";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkIsSabreProcess);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtUIR);
            this.groupBox1.Controls.Add(this.btnUIROkProcess);
            this.groupBox1.Controls.Add(this.txtUIROKProcess);
            this.groupBox1.Controls.Add(this.btnUIRFailProcess);
            this.groupBox1.Controls.Add(this.txtUIRFailProcess);
            this.groupBox1.Controls.Add(this.btnUIR);
            this.groupBox1.Location = new System.Drawing.Point(10, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(651, 124);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuración ";
            // 
            // chkIsSabreProcess
            // 
            this.chkIsSabreProcess.AutoSize = true;
            this.chkIsSabreProcess.Location = new System.Drawing.Point(9, 19);
            this.chkIsSabreProcess.Name = "chkIsSabreProcess";
            this.chkIsSabreProcess.Size = new System.Drawing.Size(139, 17);
            this.chkIsSabreProcess.TabIndex = 15;
            this.chkIsSabreProcess.Text = "¿Procesar UIR [Sabre]?";
            this.chkIsSabreProcess.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(6, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(160, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Ubicación Archivos:";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(6, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(160, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Ubicación archivos procesados:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(6, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(160, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Ubicación archivos fallidos:";
            this.label4.Visible = false;
            // 
            // txtUIR
            // 
            this.txtUIR.Location = new System.Drawing.Point(172, 41);
            this.txtUIR.Name = "txtUIR";
            this.txtUIR.Size = new System.Drawing.Size(434, 20);
            this.txtUIR.TabIndex = 7;
            // 
            // btnUIROkProcess
            // 
            this.btnUIROkProcess.Location = new System.Drawing.Point(612, 66);
            this.btnUIROkProcess.Name = "btnUIROkProcess";
            this.btnUIROkProcess.Size = new System.Drawing.Size(24, 23);
            this.btnUIROkProcess.TabIndex = 2;
            this.btnUIROkProcess.Text = "...";
            this.btnUIROkProcess.UseVisualStyleBackColor = true;
            this.btnUIROkProcess.Click += new System.EventHandler(this.btnOkProcess_Click);
            // 
            // txtUIROKProcess
            // 
            this.txtUIROKProcess.Location = new System.Drawing.Point(172, 67);
            this.txtUIROKProcess.Name = "txtUIROKProcess";
            this.txtUIROKProcess.Size = new System.Drawing.Size(434, 20);
            this.txtUIROKProcess.TabIndex = 6;
            // 
            // btnUIRFailProcess
            // 
            this.btnUIRFailProcess.Location = new System.Drawing.Point(612, 91);
            this.btnUIRFailProcess.Name = "btnUIRFailProcess";
            this.btnUIRFailProcess.Size = new System.Drawing.Size(24, 23);
            this.btnUIRFailProcess.TabIndex = 3;
            this.btnUIRFailProcess.Text = "...";
            this.btnUIRFailProcess.UseVisualStyleBackColor = true;
            this.btnUIRFailProcess.Visible = false;
            this.btnUIRFailProcess.Click += new System.EventHandler(this.btnFailProcess_Click);
            // 
            // txtUIRFailProcess
            // 
            this.txtUIRFailProcess.Location = new System.Drawing.Point(172, 93);
            this.txtUIRFailProcess.Name = "txtUIRFailProcess";
            this.txtUIRFailProcess.Size = new System.Drawing.Size(434, 20);
            this.txtUIRFailProcess.TabIndex = 5;
            this.txtUIRFailProcess.Visible = false;
            // 
            // btnUIR
            // 
            this.btnUIR.Location = new System.Drawing.Point(612, 39);
            this.btnUIR.Name = "btnUIR";
            this.btnUIR.Size = new System.Drawing.Size(24, 23);
            this.btnUIR.TabIndex = 4;
            this.btnUIR.Text = "...";
            this.btnUIR.UseVisualStyleBackColor = true;
            this.btnUIR.Click += new System.EventHandler(this.btnAIR_Click);
            // 
            // tbpKIU
            // 
            this.tbpKIU.BackColor = System.Drawing.SystemColors.Control;
            this.tbpKIU.Controls.Add(this.groupBox3);
            this.tbpKIU.Location = new System.Drawing.Point(4, 22);
            this.tbpKIU.Name = "tbpKIU";
            this.tbpKIU.Size = new System.Drawing.Size(667, 136);
            this.tbpKIU.TabIndex = 2;
            this.tbpKIU.Text = "KIU";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txtKIU);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.txtKIUProcess);
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Controls.Add(this.txtKIUFailProcess);
            this.groupBox3.Controls.Add(this.button3);
            this.groupBox3.Location = new System.Drawing.Point(8, 18);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(651, 101);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Configuración ";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(6, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(160, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Ubicación Archivos:";
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(6, 43);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(160, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Ubicación archivos procesados:";
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(6, 68);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(160, 13);
            this.label8.TabIndex = 9;
            this.label8.Text = "Ubicación archivos fallidos:";
            this.label8.Visible = false;
            // 
            // txtKIU
            // 
            this.txtKIU.Location = new System.Drawing.Point(172, 13);
            this.txtKIU.Name = "txtKIU";
            this.txtKIU.Size = new System.Drawing.Size(434, 20);
            this.txtKIU.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(612, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(24, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtKIUProcess
            // 
            this.txtKIUProcess.Location = new System.Drawing.Point(172, 39);
            this.txtKIUProcess.Name = "txtKIUProcess";
            this.txtKIUProcess.Size = new System.Drawing.Size(434, 20);
            this.txtKIUProcess.TabIndex = 6;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(612, 63);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(24, 23);
            this.button2.TabIndex = 3;
            this.button2.Text = "...";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            // 
            // txtKIUFailProcess
            // 
            this.txtKIUFailProcess.Location = new System.Drawing.Point(172, 65);
            this.txtKIUFailProcess.Name = "txtKIUFailProcess";
            this.txtKIUFailProcess.Size = new System.Drawing.Size(434, 20);
            this.txtKIUFailProcess.TabIndex = 5;
            this.txtKIUFailProcess.Visible = false;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(612, 11);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(24, 23);
            this.button3.TabIndex = 4;
            this.button3.Text = "...";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(444, 183);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 22;
            this.label5.Text = "Pais:";
            // 
            // cmbCountry
            // 
            this.cmbCountry.FormattingEnabled = true;
            this.cmbCountry.Items.AddRange(new object[] {
            "Colombia [CO]",
            "Venezuela [VE]"});
            this.cmbCountry.Location = new System.Drawing.Point(480, 180);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(121, 21);
            this.cmbCountry.TabIndex = 23;
            // 
            // cboListTravelAgencyBranches
            // 
            this.cboListTravelAgencyBranches.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboListTravelAgencyBranches.Location = new System.Drawing.Point(110, 180);
            this.cboListTravelAgencyBranches.Name = "cboListTravelAgencyBranches";
            this.cboListTravelAgencyBranches.Size = new System.Drawing.Size(328, 21);
            this.cboListTravelAgencyBranches.TabIndex = 24;
            // 
            // frmConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(696, 253);
            this.Controls.Add(this.cboListTravelAgencyBranches);
            this.Controls.Add(this.cmbCountry);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkNotifications);
            this.Controls.Add(this.tbcAIR_UIR);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfig";
            this.ShowIcon = false;
            this.Text = "Documentador Automatico - Configuración";
            this.Load += new System.EventHandler(this.frmConfig_Load);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.frmConfig_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.frmConfig_MouseUp);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tbcAIR_UIR.ResumeLayout(false);
            this.tbpAIR.ResumeLayout(false);
            this.tbpUIR.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tbpKIU.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIMRAIR;
        private System.Windows.Forms.Label lblkProccess;
        private System.Windows.Forms.Label lblFailProcess;
        private System.Windows.Forms.TextBox txtAIR;
        private System.Windows.Forms.TextBox txtOKProcess;
        private System.Windows.Forms.TextBox txtFailProcess;
        private System.Windows.Forms.Button btnAIR;
        private System.Windows.Forms.Button btnFailProcess;
        private System.Windows.Forms.Button btnOkProcess;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialogAIR;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkNotifications;
        private System.Windows.Forms.TabControl tbcAIR_UIR;
        private System.Windows.Forms.TabPage tbpAIR;
        private System.Windows.Forms.TabPage tbpUIR;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtUIR;
        private System.Windows.Forms.Button btnUIROkProcess;
        private System.Windows.Forms.TextBox txtUIROKProcess;
        private System.Windows.Forms.Button btnUIRFailProcess;
        private System.Windows.Forms.TextBox txtUIRFailProcess;
        private System.Windows.Forms.Button btnUIR;
        private System.Windows.Forms.CheckBox chkIsSabreProcess;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbCountry;
        private System.Windows.Forms.TabPage tbpKIU;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtKIU;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtKIUProcess;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtKIUFailProcess;
        private System.Windows.Forms.Button button3;
        internal System.Windows.Forms.ComboBox cboListTravelAgencyBranches;
    }    
}