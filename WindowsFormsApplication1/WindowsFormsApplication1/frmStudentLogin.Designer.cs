namespace WindowsFormsApplication1
{
    partial class frmStudentLogin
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
            this.label1 = new System.Windows.Forms.Label();
            this.StudentLogin = new System.Windows.Forms.PictureBox();
            this.lblemail = new System.Windows.Forms.Label();
            this.txtusername = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.btnloginstu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.StudentLogin)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Highlight;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SpringGreen;
            this.label1.Location = new System.Drawing.Point(326, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 39);
            this.label1.TabIndex = 1;
            this.label1.Text = "LOG IN";
            // 
            // StudentLogin
            // 
            this.StudentLogin.Image = global::WindowsFormsApplication1.Properties.Resources.studentlo;
            this.StudentLogin.Location = new System.Drawing.Point(276, 63);
            this.StudentLogin.Name = "StudentLogin";
            this.StudentLogin.Size = new System.Drawing.Size(223, 153);
            this.StudentLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.StudentLogin.TabIndex = 0;
            this.StudentLogin.TabStop = false;
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.BackColor = System.Drawing.Color.MidnightBlue;
            this.lblemail.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblemail.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblemail.Location = new System.Drawing.Point(65, 345);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(135, 39);
            this.lblemail.TabIndex = 2;
            this.lblemail.Text = "Email ID";
            // 
            // txtusername
            // 
            this.txtusername.Location = new System.Drawing.Point(246, 353);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(326, 26);
            this.txtusername.TabIndex = 3;
            this.txtusername.TextChanged += new System.EventHandler(this.txtusername_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.MidnightBlue;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(65, 430);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(168, 39);
            this.label3.TabIndex = 4;
            this.label3.Text = "Password:-";
            // 
            // txtpassword
            // 
            this.txtpassword.Location = new System.Drawing.Point(246, 438);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.PasswordChar = '*';
            this.txtpassword.Size = new System.Drawing.Size(326, 26);
            this.txtpassword.TabIndex = 5;
            // 
            // btnloginstu
            // 
            this.btnloginstu.BackColor = System.Drawing.Color.DeepPink;
            this.btnloginstu.Font = new System.Drawing.Font("Comic Sans MS", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnloginstu.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnloginstu.Location = new System.Drawing.Point(299, 539);
            this.btnloginstu.Name = "btnloginstu";
            this.btnloginstu.Size = new System.Drawing.Size(150, 54);
            this.btnloginstu.TabIndex = 6;
            this.btnloginstu.Text = "Log-In";
            this.btnloginstu.UseVisualStyleBackColor = false;
            this.btnloginstu.Click += new System.EventHandler(this.btnloginstu_Click);
            // 
            // frmStudentLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.main45;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(792, 642);
            this.Controls.Add(this.btnloginstu);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtusername);
            this.Controls.Add(this.lblemail);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.StudentLogin);
            this.Name = "frmStudentLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmStudentLogin";
            this.Load += new System.EventHandler(this.frmStudentLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.StudentLogin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox StudentLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Button btnloginstu;
    }
}