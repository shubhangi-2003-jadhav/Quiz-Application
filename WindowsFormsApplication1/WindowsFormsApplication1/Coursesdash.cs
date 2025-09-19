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
    public partial class Coursesdash : Form
    {
        public Coursesdash()
        {
            InitializeComponent();
        }

        private void Coursesdash_Load(object sender, EventArgs e)
        {

        }

        private void btnTotalStd_Click(object sender, EventArgs e)
        {
            AddCourse Ac = new AddCourse();
            Ac.Show();
            this.Hide();

        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
           
            frmAdminInfo Dcou = new frmAdminInfo();
            Dcou.Show();
            this.Hide();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
           
            StudentDash StCou = new StudentDash();
            StCou.Show();
            this.Hide();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
            Coursesdash Cou = new Coursesdash();
            Cou.Show();
            this.Hide();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
       
            QuestionsDash QCou = new QuestionsDash();
            QCou.Show();
            this.Hide();
        }

        private void btnViewCourse_Click(object sender, EventArgs e)
        {
            ViewCourse Vs = new ViewCourse();
            Vs.Show();
            this.Hide();
        }
    }
}
