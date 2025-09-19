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
    public partial class frmAdminInfo : Form
    {
        OleDbConnection cn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");

        public frmAdminInfo()
        {
            InitializeComponent();
        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            
            frmAdminInfo Af = new frmAdminInfo();
            Af.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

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

        private void frmAdminInfo_Load(object sender, EventArgs e)
        {
            cn.Open();
            lblAdmin.Text = Login_page.AdminName.ToString();

            //Show Students
            OleDbCommand cmdshowstudent = new OleDbCommand("select count(studentid) from student_registration",cn);
            OleDbDataReader drshowstudent = cmdshowstudent.ExecuteReader();
            while (drshowstudent.Read())
            {
                lblTotalStudents.Text = drshowstudent[0].ToString();
            }
            //End

            //Show courses
            OleDbCommand cmdshowcourses = new OleDbCommand("select count(id) from add_subject", cn);
            OleDbDataReader drshowcourses = cmdshowcourses.ExecuteReader();
            while (drshowcourses.Read())
            {
                lblTotalCourses.Text = drshowcourses[0].ToString();
            }
            //End
            
            //Show questions
            OleDbCommand cmdshowQuestions = new OleDbCommand("select count(Q_Id) from Questions_Answers", cn);
            OleDbDataReader drshowQue = cmdshowQuestions.ExecuteReader();
            while (drshowQue.Read())
            {
                lblTotalQue.Text = drshowQue[0].ToString();
            }
            //end
        }

        private void lblTotalStudents_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
           
        }

        private void lblAdmin_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }
    }
}
