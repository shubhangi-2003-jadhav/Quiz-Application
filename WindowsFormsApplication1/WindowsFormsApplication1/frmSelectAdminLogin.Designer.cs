namespace WindowsFormsApplication1
{
    partial class frmSelectAdminLogin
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
            this.btnAdminLogin = new System.Windows.Forms.Button();
            this.btnAdminSignUp = new System.Windows.Forms.Button();
            this.LblAdminOR = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAdminLogin
            // 
            this.btnAdminLogin.BackColor = System.Drawing.Color.Crimson;
            this.btnAdminLogin.Font = new System.Drawing.Font("Century Schoolbook", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminLogin.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAdminLogin.Location = new System.Drawing.Point(119, 266);
            this.btnAdminLogin.Name = "btnAdminLogin";
            this.btnAdminLogin.Size = new System.Drawing.Size(268, 58);
            this.btnAdminLogin.TabIndex = 0;
            this.btnAdminLogin.Text = "Login";
            this.btnAdminLogin.UseVisualStyleBackColor = false;
            this.btnAdminLogin.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnAdminSignUp
            // 
            this.btnAdminSignUp.BackColor = System.Drawing.Color.Crimson;
            this.btnAdminSignUp.Font = new System.Drawing.Font("Century Schoolbook", 16F, System.Drawing.FontStyle.Bold);
            this.btnAdminSignUp.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdminSignUp.Location = new System.Drawing.Point(119, 399);
            this.btnAdminSignUp.Name = "btnAdminSignUp";
            this.btnAdminSignUp.Size = new System.Drawing.Size(268, 50);
            this.btnAdminSignUp.TabIndex = 1;
            this.btnAdminSignUp.Text = "SignUp";
            this.btnAdminSignUp.UseVisualStyleBackColor = false;
            this.btnAdminSignUp.Click += new System.EventHandler(this.btnAdminSignUp_Click);
            // 
            // LblAdminOR
            // 
            this.LblAdminOR.AutoSize = true;
            this.LblAdminOR.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblAdminOR.Location = new System.Drawing.Point(225, 348);
            this.LblAdminOR.Name = "LblAdminOR";
            this.LblAdminOR.Size = new System.Drawing.Size(49, 28);
            this.LblAdminOR.TabIndex = 2;
            this.LblAdminOR.Text = "OR";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources.Admin_Logo2;
            this.pictureBox1.Location = new System.Drawing.Point(187, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(143, 136);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // frmSelectAdminLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.main410;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(550, 612);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LblAdminOR);
            this.Controls.Add(this.btnAdminSignUp);
            this.Controls.Add(this.btnAdminLogin);
            this.Name = "frmSelectAdminLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSelectAdminLogin";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAdminLogin;
        private System.Windows.Forms.Button btnAdminSignUp;
        private System.Windows.Forms.Label LblAdminOR;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}