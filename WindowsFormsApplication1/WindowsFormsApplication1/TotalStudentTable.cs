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
    public partial class TotalStudentTable : Form
    {
        public TotalStudentTable()
        {
            InitializeComponent();
        }

        private void TotalStudentTable_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quizDBDataSet1.Student_Registration' table. You can move, or remove it, as needed.
            this.student_RegistrationTableAdapter.Fill(this.quizDBDataSet1.Student_Registration);

        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            
            frmAdminInfo fm = new frmAdminInfo();
            fm.Show();
            this.Hide();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            
            StudentDash sd = new StudentDash();
            sd.Show();
            this.Hide();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
          
            Coursesdash cd = new Coursesdash();
            cd.Show();
            this.Hide();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
        
            QuestionsDash qd = new QuestionsDash();
            qd.Show();
            this.Hide();
        }
    }
}
