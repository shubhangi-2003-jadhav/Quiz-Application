namespace WindowsFormsApplication1
{
    partial class UserAdminLogin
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
            this.btnAdLog = new System.Windows.Forms.Button();
            this.btnStudLog = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAdLog
            // 
            this.btnAdLog.BackColor = System.Drawing.Color.LightGreen;
            this.btnAdLog.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdLog.ForeColor = System.Drawing.Color.Black;
            this.btnAdLog.Location = new System.Drawing.Point(499, 683);
            this.btnAdLog.Name = "btnAdLog";
            this.btnAdLog.Size = new System.Drawing.Size(374, 62);
            this.btnAdLog.TabIndex = 0;
            this.btnAdLog.Text = "Admin Login";
            this.btnAdLog.UseVisualStyleBackColor = false;
            this.btnAdLog.Click += new System.EventHandler(this.btnAdLog_Click);
            // 
            // btnStudLog
            // 
            this.btnStudLog.BackColor = System.Drawing.Color.LightGreen;
            this.btnStudLog.Font = new System.Drawing.Font("Franklin Gothic Demi", 16F);
            this.btnStudLog.Location = new System.Drawing.Point(1092, 683);
            this.btnStudLog.Name = "btnStudLog";
            this.btnStudLog.Size = new System.Drawing.Size(369, 62);
            this.btnStudLog.TabIndex = 1;
            this.btnStudLog.Text = "Student Login";
            this.btnStudLog.UseVisualStyleBackColor = false;
            this.btnStudLog.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources.Admin_Logo1;
            this.pictureBox1.Location = new System.Drawing.Point(531, 293);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(312, 300);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsFormsApplication1.Properties.Resources.stuimge;
            this.pictureBox2.Location = new System.Drawing.Point(1111, 293);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(339, 300);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // UserAdminLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.main44;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1811, 888);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnStudLog);
            this.Controls.Add(this.btnAdLog);
            this.Name = "UserAdminLogin";
            this.Text = "UserAdminLogin";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAdLog;
        private System.Windows.Forms.Button btnStudLog;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}