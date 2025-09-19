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
    public partial class QuestionsDash : Form
    {
        public QuestionsDash()
        {
            InitializeComponent();
        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            frmAdminInfo Dqu = new frmAdminInfo();
            Dqu.Show();
            this.Hide();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            StudentDash Squ = new StudentDash();
            Squ.Show();
            this.Hide();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
           
            Coursesdash Cqu = new Coursesdash();
            Cqu.Show();
            this.Hide();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
            QuestionsDash Que = new QuestionsDash();
            Que.Show();
            this.Hide();
        }

        private void btnAddQue_Click(object sender, EventArgs e)
        {
          
            frmAddQuestion Add = new frmAddQuestion();
            Add.Show();
        }

        private void btnViewQue_Click(object sender, EventArgs e)
        {
            ViewQuestions VS = new ViewQuestions();
            VS.Show();
        }
    }
}
