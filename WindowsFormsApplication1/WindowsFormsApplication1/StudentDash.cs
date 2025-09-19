using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StudentDash : Form
    {
        public StudentDash()
        {
            InitializeComponent();
        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
           
            frmAdminInfo AI = new frmAdminInfo();
            AI.Show();
            this.Hide();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            StudentDash Dstd = new StudentDash();
            Dstd.Show();
            this.Hide();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
            
            Coursesdash Cstd = new Coursesdash();
            Cstd.Show();
            this.Hide();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
            
            QuestionsDash Qstd = new QuestionsDash();
            Qstd.Show();
            this.Hide();
        }

        private void btnTotalStd_Click(object sender, EventArgs e)
        {
            TotalStudentTable tt = new TotalStudentTable();
            tt.Show();
            this.Hide();

        }

        private void btnTotalCource_Click(object sender, EventArgs e)
        {
            StudentMarks SM = new StudentMarks();
            SM.Show();
            this.Hide();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentFeedback SF = new StudentFeedback();
            SF.Show();
        }
    }
}
