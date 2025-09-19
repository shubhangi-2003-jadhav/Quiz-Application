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
    public partial class StudentMarks : Form
    {
        public StudentMarks()
        {
            InitializeComponent();
        }

        private void StudentMarks_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quizDBDataSet2.Student_result' table. You can move, or remove it, as needed.
            this.student_resultTableAdapter1.Fill(this.quizDBDataSet2.Student_result);
            // TODO: This line of code loads data into the 'quizDBDataSet.Student_result' table. You can move, or remove it, as needed.
            this.student_resultTableAdapter.Fill(this.quizDBDataSet.Student_result);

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
