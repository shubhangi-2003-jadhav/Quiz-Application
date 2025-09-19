namespace WindowsFormsApplication1
{
    partial class frmAdminRegistration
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
            this.components = new System.ComponentModel.Container();
            this.AdminRegister = new System.Windows.Forms.Label();
            this.AdminName = new System.Windows.Forms.Label();
            this.txtAdminName = new System.Windows.Forms.TextBox();
            this.AdminPassword = new System.Windows.Forms.Label();
            this.AdminEmailID = new System.Windows.Forms.Label();
            this.txtAdminPwd = new System.Windows.Forms.TextBox();
            this.txtAdminEmail = new System.Windows.Forms.TextBox();
            this.txtCnPwd = new System.Windows.Forms.TextBox();
            this.txtAdminMbNo = new System.Windows.Forms.TextBox();
            this.AdminMbNo = new System.Windows.Forms.Label();
            this.CnPwd = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbQualification = new System.Windows.Forms.ComboBox();
            this.btnAdminSave = new System.Windows.Forms.Button();
            this.btnAdminReset = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAdminId = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // AdminRegister
            // 
            this.AdminRegister.AutoSize = true;
            this.AdminRegister.BackColor = System.Drawing.Color.SkyBlue;
            this.AdminRegister.Font = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminRegister.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.AdminRegister.Location = new System.Drawing.Point(184, 32);
            this.AdminRegister.Name = "AdminRegister";
            this.AdminRegister.Size = new System.Drawing.Size(453, 50);
            this.AdminRegister.TabIndex = 0;
            this.AdminRegister.Text = "Admin Registration Form";
            // 
            // AdminName
            // 
            this.AdminName.AutoSize = true;
            this.AdminName.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminName.Location = new System.Drawing.Point(56, 167);
            this.AdminName.Name = "AdminName";
            this.AdminName.Size = new System.Drawing.Size(176, 28);
            this.AdminName.TabIndex = 1;
            this.AdminName.Text = "Admin Name :";
            // 
            // txtAdminName
            // 
            this.txtAdminName.Location = new System.Drawing.Point(282, 167);
            this.txtAdminName.Name = "txtAdminName";
            this.txtAdminName.Size = new System.Drawing.Size(312, 26);
            this.txtAdminName.TabIndex = 2;
            this.txtAdminName.TextChanged += new System.EventHandler(this.txtAdminName_TextChanged);
            // 
            // AdminPassword
            // 
            this.AdminPassword.AutoSize = true;
            this.AdminPassword.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminPassword.Location = new System.Drawing.Point(100, 450);
            this.AdminPassword.Name = "AdminPassword";
            this.AdminPassword.Size = new System.Drawing.Size(132, 28);
            this.AdminPassword.TabIndex = 3;
            this.AdminPassword.Text = "Password :";
            // 
            // AdminEmailID
            // 
            this.AdminEmailID.AutoSize = true;
            this.AdminEmailID.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminEmailID.Location = new System.Drawing.Point(92, 370);
            this.AdminEmailID.Name = "AdminEmailID";
            this.AdminEmailID.Size = new System.Drawing.Size(140, 28);
            this.AdminEmailID.TabIndex = 4;
            this.AdminEmailID.Text = " Email ID :";
            // 
            // txtAdminPwd
            // 
            this.txtAdminPwd.Location = new System.Drawing.Point(282, 450);
            this.txtAdminPwd.Name = "txtAdminPwd";
            this.txtAdminPwd.PasswordChar = '*';
            this.txtAdminPwd.Size = new System.Drawing.Size(312, 26);
            this.txtAdminPwd.TabIndex = 5;
            // 
            // txtAdminEmail
            // 
            this.txtAdminEmail.Location = new System.Drawing.Point(282, 373);
            this.txtAdminEmail.Name = "txtAdminEmail";
            this.txtAdminEmail.Size = new System.Drawing.Size(312, 26);
            this.txtAdminEmail.TabIndex = 6;
            this.txtAdminEmail.TextChanged += new System.EventHandler(this.txtAdminEmail_TextChanged);
            // 
            // txtCnPwd
            // 
            this.txtCnPwd.Location = new System.Drawing.Point(282, 514);
            this.txtCnPwd.Name = "txtCnPwd";
            this.txtCnPwd.PasswordChar = '*';
            this.txtCnPwd.Size = new System.Drawing.Size(312, 26);
            this.txtCnPwd.TabIndex = 7;
            // 
            // txtAdminMbNo
            // 
            this.txtAdminMbNo.Location = new System.Drawing.Point(282, 309);
            this.txtAdminMbNo.Name = "txtAdminMbNo";
            this.txtAdminMbNo.Size = new System.Drawing.Size(312, 26);
            this.txtAdminMbNo.TabIndex = 8;
            // 
            // AdminMbNo
            // 
            this.AdminMbNo.AutoSize = true;
            this.AdminMbNo.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminMbNo.Location = new System.Drawing.Point(28, 309);
            this.AdminMbNo.Name = "AdminMbNo";
            this.AdminMbNo.Size = new System.Drawing.Size(204, 28);
            this.AdminMbNo.TabIndex = 9;
            this.AdminMbNo.Text = "Mobile Number :";
            // 
            // CnPwd
            // 
            this.CnPwd.AutoSize = true;
            this.CnPwd.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CnPwd.Location = new System.Drawing.Point(12, 514);
            this.CnPwd.Name = "CnPwd";
            this.CnPwd.Size = new System.Drawing.Size(240, 28);
            this.CnPwd.TabIndex = 10;
            this.CnPwd.Text = " Confirm Password :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(57, 234);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 28);
            this.label1.TabIndex = 11;
            this.label1.Text = "Qualification :";
            // 
            // cmbQualification
            // 
            this.cmbQualification.FormattingEnabled = true;
            this.cmbQualification.Items.AddRange(new object[] {
            "BCA",
            "BTECH",
            "MCA",
            "MTECH",
            "BSC(IT)",
            "BE(Computer)",
            "Other"});
            this.cmbQualification.Location = new System.Drawing.Point(282, 234);
            this.cmbQualification.Name = "cmbQualification";
            this.cmbQualification.Size = new System.Drawing.Size(312, 28);
            this.cmbQualification.TabIndex = 12;
            // 
            // btnAdminSave
            // 
            this.btnAdminSave.BackColor = System.Drawing.Color.OrangeRed;
            this.btnAdminSave.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminSave.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdminSave.Location = new System.Drawing.Point(260, 587);
            this.btnAdminSave.Name = "btnAdminSave";
            this.btnAdminSave.Size = new System.Drawing.Size(173, 43);
            this.btnAdminSave.TabIndex = 13;
            this.btnAdminSave.Text = "Save";
            this.btnAdminSave.UseVisualStyleBackColor = false;
            this.btnAdminSave.Click += new System.EventHandler(this.btnAdminSave_Click);
            // 
            // btnAdminReset
            // 
            this.btnAdminReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAdminReset.Font = new System.Drawing.Font("Lucida Bright", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminReset.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdminReset.Location = new System.Drawing.Point(479, 585);
            this.btnAdminReset.Name = "btnAdminReset";
            this.btnAdminReset.Size = new System.Drawing.Size(184, 46);
            this.btnAdminReset.TabIndex = 14;
            this.btnAdminReset.Text = "Reset";
            this.btnAdminReset.UseVisualStyleBackColor = false;
            this.btnAdminReset.Click += new System.EventHandler(this.btnAdminReset_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Imprint MT Shadow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(97, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 28);
            this.label2.TabIndex = 15;
            this.label2.Text = "Admin ID:";
            // 
            // txtAdminId
            // 
            this.txtAdminId.Location = new System.Drawing.Point(282, 116);
            this.txtAdminId.Name = "txtAdminId";
            this.txtAdminId.Size = new System.Drawing.Size(312, 26);
            this.txtAdminId.TabIndex = 16;
            this.txtAdminId.TextChanged += new System.EventHandler(this.txtAdminId_TextChanged);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // frmAdminRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.main46;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(778, 670);
            this.Controls.Add(this.txtAdminId);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnAdminReset);
            this.Controls.Add(this.btnAdminSave);
            this.Controls.Add(this.cmbQualification);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CnPwd);
            this.Controls.Add(this.AdminMbNo);
            this.Controls.Add(this.txtAdminMbNo);
            this.Controls.Add(this.txtCnPwd);
            this.Controls.Add(this.txtAdminEmail);
            this.Controls.Add(this.txtAdminPwd);
            this.Controls.Add(this.AdminEmailID);
            this.Controls.Add(this.AdminPassword);
            this.Controls.Add(this.txtAdminName);
            this.Controls.Add(this.AdminName);
            this.Controls.Add(this.AdminRegister);
            this.Name = "frmAdminRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAdminRegistration";
            this.Load += new System.EventHandler(this.frmAdminRegistration_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label AdminRegister;
        private System.Windows.Forms.Label AdminName;
        private System.Windows.Forms.TextBox txtAdminName;
        private System.Windows.Forms.Label AdminPassword;
        private System.Windows.Forms.Label AdminEmailID;
        private System.Windows.Forms.TextBox txtAdminPwd;
        private System.Windows.Forms.TextBox txtAdminEmail;
        private System.Windows.Forms.TextBox txtCnPwd;
        private System.Windows.Forms.TextBox txtAdminMbNo;
        private System.Windows.Forms.Label AdminMbNo;
        private System.Windows.Forms.Label CnPwd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbQualification;
        private System.Windows.Forms.Button btnAdminSave;
        private System.Windows.Forms.Button btnAdminReset;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAdminId;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}