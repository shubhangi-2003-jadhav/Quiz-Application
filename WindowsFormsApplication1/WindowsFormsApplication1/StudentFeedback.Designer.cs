namespace WindowsFormsApplication1
{
    partial class StudentFeedback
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
            this.panel8 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.btnAdminDash = new System.Windows.Forms.Button();
            this.btnAdQue = new System.Windows.Forms.Button();
            this.btnAdStud = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.SidebarAdmin = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.studentFullNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.q1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.q2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.q3DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.q4DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.feedbackBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.quizDBDataSet5 = new WindowsFormsApplication1.QuizDBDataSet5();
            this.feedbackTableAdapter = new WindowsFormsApplication1.QuizDBDataSet5TableAdapters.FeedbackTableAdapter();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.feedbackBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quizDBDataSet5)).BeginInit();
            this.SuspendLayout();
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel8.Location = new System.Drawing.Point(297, 4);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1714, 58);
            this.panel8.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.lblAdmin);
            this.panel1.Controls.Add(this.lblMenu);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Location = new System.Drawing.Point(3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(316, 1500);
            this.panel1.TabIndex = 3;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.Black;
            this.panel7.Location = new System.Drawing.Point(291, 0);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(849, 56);
            this.panel7.TabIndex = 1;
            // 
            // panel6
            // 
            this.panel6.Location = new System.Drawing.Point(291, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(920, 100);
            this.panel6.TabIndex = 1;
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmin.ForeColor = System.Drawing.Color.White;
            this.lblAdmin.Location = new System.Drawing.Point(89, 219);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(118, 38);
            this.lblAdmin.TabIndex = 1;
            this.lblAdmin.Text = "Admin";
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.ForeColor = System.Drawing.Color.White;
            this.lblMenu.Location = new System.Drawing.Point(104, 17);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(78, 32);
            this.lblMenu.TabIndex = 1;
            this.lblMenu.Text = "Menu";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.pictureBox7);
            this.panel4.Controls.Add(this.pictureBox5);
            this.panel4.Controls.Add(this.pictureBox4);
            this.panel4.Controls.Add(this.btnAdminDash);
            this.panel4.Controls.Add(this.btnAdQue);
            this.panel4.Controls.Add(this.btnAdStud);
            this.panel4.Location = new System.Drawing.Point(3, 273);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(267, 554);
            this.panel4.TabIndex = 6;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = global::WindowsFormsApplication1.Properties.Resources.help1;
            this.pictureBox7.Location = new System.Drawing.Point(6, 313);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(53, 40);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 32;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::WindowsFormsApplication1.Properties.Resources.stud;
            this.pictureBox5.Location = new System.Drawing.Point(8, 169);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(51, 68);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 32;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::WindowsFormsApplication1.Properties.Resources.dashbrd_icon;
            this.pictureBox4.Location = new System.Drawing.Point(12, 37);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(46, 50);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 32;
            this.pictureBox4.TabStop = false;
            // 
            // btnAdminDash
            // 
            this.btnAdminDash.BackColor = System.Drawing.Color.Red;
            this.btnAdminDash.Font = new System.Drawing.Font("Calisto MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminDash.ForeColor = System.Drawing.Color.White;
            this.btnAdminDash.Location = new System.Drawing.Point(64, 37);
            this.btnAdminDash.Name = "btnAdminDash";
            this.btnAdminDash.Size = new System.Drawing.Size(187, 67);
            this.btnAdminDash.TabIndex = 1;
            this.btnAdminDash.Text = "Dashboard";
            this.btnAdminDash.UseVisualStyleBackColor = false;
            this.btnAdminDash.Click += new System.EventHandler(this.btnAdminDash_Click);
            // 
            // btnAdQue
            // 
            this.btnAdQue.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnAdQue.Font = new System.Drawing.Font("Calisto MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdQue.ForeColor = System.Drawing.Color.White;
            this.btnAdQue.Location = new System.Drawing.Point(64, 313);
            this.btnAdQue.Name = "btnAdQue";
            this.btnAdQue.Size = new System.Drawing.Size(187, 67);
            this.btnAdQue.TabIndex = 5;
            this.btnAdQue.Text = "Questions";
            this.btnAdQue.UseVisualStyleBackColor = false;
            this.btnAdQue.Click += new System.EventHandler(this.btnAdQue_Click);
            // 
            // btnAdStud
            // 
            this.btnAdStud.BackColor = System.Drawing.Color.DarkOrchid;
            this.btnAdStud.Font = new System.Drawing.Font("Calisto MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdStud.ForeColor = System.Drawing.Color.White;
            this.btnAdStud.Location = new System.Drawing.Point(64, 169);
            this.btnAdStud.Name = "btnAdStud";
            this.btnAdStud.Size = new System.Drawing.Size(187, 67);
            this.btnAdStud.TabIndex = 3;
            this.btnAdStud.Text = "Student";
            this.btnAdStud.UseVisualStyleBackColor = false;
            this.btnAdStud.Click += new System.EventHandler(this.btnAdStud_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.pictureBox1);
            this.panel5.Location = new System.Drawing.Point(92, 78);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(115, 119);
            this.panel5.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources.Admin_Logo3;
            this.pictureBox1.Location = new System.Drawing.Point(-11, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(126, 136);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel3.Location = new System.Drawing.Point(10, 55);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(275, 1);
            this.panel3.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.SidebarAdmin);
            this.panel2.Location = new System.Drawing.Point(10, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(69, 50);
            this.panel2.TabIndex = 1;
            // 
            // SidebarAdmin
            // 
            this.SidebarAdmin.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.menu_im1;
            this.SidebarAdmin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.SidebarAdmin.Location = new System.Drawing.Point(8, 3);
            this.SidebarAdmin.Name = "SidebarAdmin";
            this.SidebarAdmin.Size = new System.Drawing.Size(58, 43);
            this.SidebarAdmin.TabIndex = 2;
            this.SidebarAdmin.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.studentFullNameDataGridViewTextBoxColumn,
            this.q1DataGridViewTextBoxColumn,
            this.q2DataGridViewTextBoxColumn,
            this.q3DataGridViewTextBoxColumn,
            this.q4DataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.feedbackBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(582, 162);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(788, 384);
            this.dataGridView1.TabIndex = 5;
            // 
            // studentFullNameDataGridViewTextBoxColumn
            // 
            this.studentFullNameDataGridViewTextBoxColumn.DataPropertyName = "Student_Full_Name";
            this.studentFullNameDataGridViewTextBoxColumn.HeaderText = "Student_Full_Name";
            this.studentFullNameDataGridViewTextBoxColumn.Name = "studentFullNameDataGridViewTextBoxColumn";
            // 
            // q1DataGridViewTextBoxColumn
            // 
            this.q1DataGridViewTextBoxColumn.DataPropertyName = "Q1";
            this.q1DataGridViewTextBoxColumn.HeaderText = "Q1";
            this.q1DataGridViewTextBoxColumn.Name = "q1DataGridViewTextBoxColumn";
            // 
            // q2DataGridViewTextBoxColumn
            // 
            this.q2DataGridViewTextBoxColumn.DataPropertyName = "Q2";
            this.q2DataGridViewTextBoxColumn.HeaderText = "Q2";
            this.q2DataGridViewTextBoxColumn.Name = "q2DataGridViewTextBoxColumn";
            // 
            // q3DataGridViewTextBoxColumn
            // 
            this.q3DataGridViewTextBoxColumn.DataPropertyName = "Q3";
            this.q3DataGridViewTextBoxColumn.HeaderText = "Q3";
            this.q3DataGridViewTextBoxColumn.Name = "q3DataGridViewTextBoxColumn";
            // 
            // q4DataGridViewTextBoxColumn
            // 
            this.q4DataGridViewTextBoxColumn.DataPropertyName = "Q4";
            this.q4DataGridViewTextBoxColumn.HeaderText = "Q4";
            this.q4DataGridViewTextBoxColumn.Name = "q4DataGridViewTextBoxColumn";
            // 
            // feedbackBindingSource
            // 
            this.feedbackBindingSource.DataMember = "Feedback";
            this.feedbackBindingSource.DataSource = this.quizDBDataSet5;
            // 
            // quizDBDataSet5
            // 
            this.quizDBDataSet5.DataSetName = "QuizDBDataSet5";
            this.quizDBDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // feedbackTableAdapter
            // 
            this.feedbackTableAdapter.ClearBeforeFill = true;
            // 
            // StudentFeedback
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.main410;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1789, 868);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel1);
            this.Name = "StudentFeedback";
            this.Text = "StudentFeedback";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.StudentFeedback_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.feedbackBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quizDBDataSet5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button btnAdminDash;
        private System.Windows.Forms.Button btnAdQue;
        private System.Windows.Forms.Button btnAdStud;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button SidebarAdmin;
        private System.Windows.Forms.DataGridView dataGridView1;
        private QuizDBDataSet5 quizDBDataSet5;
        private System.Windows.Forms.BindingSource feedbackBindingSource;
        private QuizDBDataSet5TableAdapters.FeedbackTableAdapter feedbackTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentFullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn q1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn q2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn q3DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn q4DataGridViewTextBoxColumn;
    }
}