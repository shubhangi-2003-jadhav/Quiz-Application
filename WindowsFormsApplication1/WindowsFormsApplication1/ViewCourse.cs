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
    public partial class ViewCourse : Form
    {
        public ViewCourse()
        {
            InitializeComponent();
        }

        private void ViewCourse_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quizDBDataSet4.Addcourse' table. You can move, or remove it, as needed.
            this.addcourseTableAdapter.Fill(this.quizDBDataSet4.Addcourse);

        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            frmAdminInfo fm = new frmAdminInfo();
                fm.Show();
                this.Hide();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            StudentDash SD = new StudentDash();
            SD.Show();
             this.Hide();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
            Coursesdash CD = new Coursesdash();
            CD.Show();
            this.Hide();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
            QuestionsDash QD = new QuestionsDash();
            QD.Show();
            this.Hide();
        }
    }
}
