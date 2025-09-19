namespace WindowsFormsApplication1
{
    partial class frmTest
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
            this.lblTopicName = new System.Windows.Forms.Label();
            this.lblSubjectName = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.optQ2 = new System.Windows.Forms.RadioButton();
            this.optQ3 = new System.Windows.Forms.RadioButton();
            this.optQ4 = new System.Windows.Forms.RadioButton();
            this.btnnxt = new System.Windows.Forms.Button();
            this.optQ1 = new System.Windows.Forms.RadioButton();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.examTimer = new System.Windows.Forms.Timer(this.components);
            this.btnQuit = new System.Windows.Forms.Button();
            this.lblQno = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTopicName
            // 
            this.lblTopicName.AutoSize = true;
            this.lblTopicName.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopicName.Location = new System.Drawing.Point(424, 19);
            this.lblTopicName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTopicName.Name = "lblTopicName";
            this.lblTopicName.Size = new System.Drawing.Size(740, 54);
            this.lblTopicName.TabIndex = 0;
            this.lblTopicName.Text = "Basics of Java Programming";
            this.lblTopicName.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblSubjectName
            // 
            this.lblSubjectName.AutoSize = true;
            this.lblSubjectName.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubjectName.Location = new System.Drawing.Point(43, 19);
            this.lblSubjectName.Name = "lblSubjectName";
            this.lblSubjectName.Size = new System.Drawing.Size(74, 38);
            this.lblSubjectName.TabIndex = 1;
            this.lblSubjectName.Text = "Java";
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Font = new System.Drawing.Font("Imprint MT Shadow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.Location = new System.Drawing.Point(132, 93);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(422, 42);
            this.lblQuestion.TabIndex = 2;
            this.lblQuestion.Text = " Who has developed Java ?";
            this.lblQuestion.Click += new System.EventHandler(this.lblQuestion_Click);
            // 
            // optQ2
            // 
            this.optQ2.AutoSize = true;
            this.optQ2.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optQ2.Location = new System.Drawing.Point(485, 273);
            this.optQ2.Name = "optQ2";
            this.optQ2.Size = new System.Drawing.Size(236, 42);
            this.optQ2.TabIndex = 4;
            this.optQ2.TabStop = true;
            this.optQ2.Text = "James Gosling";
            this.optQ2.UseVisualStyleBackColor = true;
            // 
            // optQ3
            // 
            this.optQ3.AutoSize = true;
            this.optQ3.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optQ3.Location = new System.Drawing.Point(485, 345);
            this.optQ3.Name = "optQ3";
            this.optQ3.Size = new System.Drawing.Size(303, 42);
            this.optQ3.TabIndex = 5;
            this.optQ3.TabStop = true;
            this.optQ3.Text = "Guido van Rossum";
            this.optQ3.UseVisualStyleBackColor = true;
            // 
            // optQ4
            // 
            this.optQ4.AutoSize = true;
            this.optQ4.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optQ4.Location = new System.Drawing.Point(488, 422);
            this.optQ4.Name = "optQ4";
            this.optQ4.Size = new System.Drawing.Size(247, 42);
            this.optQ4.TabIndex = 6;
            this.optQ4.TabStop = true;
            this.optQ4.Text = "Dennis Ritchie";
            this.optQ4.UseVisualStyleBackColor = true;
            // 
            // btnnxt
            // 
            this.btnnxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnnxt.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnxt.ForeColor = System.Drawing.Color.White;
            this.btnnxt.Location = new System.Drawing.Point(481, 571);
            this.btnnxt.Name = "btnnxt";
            this.btnnxt.Size = new System.Drawing.Size(168, 51);
            this.btnnxt.TabIndex = 7;
            this.btnnxt.Text = "Next";
            this.btnnxt.UseVisualStyleBackColor = false;
            this.btnnxt.Click += new System.EventHandler(this.btnnxt_Click);
            // 
            // optQ1
            // 
            this.optQ1.AutoSize = true;
            this.optQ1.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optQ1.Location = new System.Drawing.Point(485, 208);
            this.optQ1.Name = "optQ1";
            this.optQ1.Size = new System.Drawing.Size(254, 42);
            this.optQ1.TabIndex = 9;
            this.optQ1.TabStop = true;
            this.optQ1.Text = "Charls Babbage";
            this.optQ1.UseVisualStyleBackColor = true;
            this.optQ1.CheckedChanged += new System.EventHandler(this.optQ1_CheckedChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(1068, 121);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(82, 38);
            this.lblDate.TabIndex = 12;
            this.lblDate.Text = "Date";
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.Location = new System.Drawing.Point(1068, 197);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(91, 38);
            this.lblTimer.TabIndex = 13;
            this.lblTimer.Text = "Time";
            // 
            // examTimer
            // 
            this.examTimer.Enabled = true;
            this.examTimer.Interval = 1000;
            this.examTimer.Tick += new System.EventHandler(this.examTimer_Tick);
            // 
            // btnQuit
            // 
            this.btnQuit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnQuit.Font = new System.Drawing.Font("Imprint MT Shadow", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.White;
            this.btnQuit.Location = new System.Drawing.Point(672, 571);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(168, 51);
            this.btnQuit.TabIndex = 10;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = false;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // lblQno
            // 
            this.lblQno.AutoSize = true;
            this.lblQno.Font = new System.Drawing.Font("Imprint MT Shadow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQno.Location = new System.Drawing.Point(33, 93);
            this.lblQno.Name = "lblQno";
            this.lblQno.Size = new System.Drawing.Size(71, 42);
            this.lblQno.TabIndex = 14;
            this.lblQno.Text = "Q.1";
            this.lblQno.Click += new System.EventHandler(this.lblQno_Click);
            // 
            // frmTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApplication1.Properties.Resources.main410;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1768, 905);
            this.Controls.Add(this.lblQno);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.optQ1);
            this.Controls.Add(this.btnnxt);
            this.Controls.Add(this.optQ4);
            this.Controls.Add(this.optQ3);
            this.Controls.Add(this.optQ2);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.lblSubjectName);
            this.Controls.Add(this.lblTopicName);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmTest";
            this.Text = "Test";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTest_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTopicName;
        private System.Windows.Forms.Label lblSubjectName;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.RadioButton optQ2;
        private System.Windows.Forms.RadioButton optQ3;
        private System.Windows.Forms.RadioButton optQ4;
        private System.Windows.Forms.Button btnnxt;
        private System.Windows.Forms.RadioButton optQ1;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Timer examTimer;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Label lblQno;
    }
}