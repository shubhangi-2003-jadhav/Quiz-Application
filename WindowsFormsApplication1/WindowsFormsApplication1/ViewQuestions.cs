using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace WindowsFormsApplication1
{
    public partial class ViewQuestions : Form
    {
        OleDbConnection cn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");
        public ViewQuestions()
        {
            InitializeComponent();
        }
       /* private void displayQuestion()
        {
            DataSet ds = new DataSet();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Questions_Answers where Subject='" + cmbSelectSubject.Text + "'", cn);
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }
        private void showSubject()
        {
            OleDbCommand cmdShow = new OleDbCommand("select SubjectName from add_Subject", cn);
            OleDbDataReader drShow = cmdShow.ExecuteReader();
            while (drShow.Read())
            {
                cmbSelectSubject.Items.Add(drShow[0].ToString());
               
            }
        }*/

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            frmAdminInfo fa = new frmAdminInfo();
            fa.Show();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            StudentDash SD = new StudentDash();
            SD.Show();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
            Coursesdash cd = new Coursesdash();
            cd.Show();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
            QuestionsDash Qd = new QuestionsDash();
            Qd.Show();
        }

        private void ViewQuestions_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quizDBDataSet3.Questions_Answers' table. You can move, or remove it, as needed.
            this.questions_AnswersTableAdapter.Fill(this.quizDBDataSet3.Questions_Answers);
            cn.Open();
            //showSubject();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void cmbSelectSubject_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
