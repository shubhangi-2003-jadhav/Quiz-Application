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
    public partial class AddCourse : Form
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");

        public AddCourse()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            con.Open();
            MAX();
        }
        private void MAX()
        {
            string strMAX = "SELECT max(ID)+1 FROM addcourse";
            OleDbCommand cmdMAX = new OleDbCommand(strMAX, con);
            OleDbDataReader drMAX = cmdMAX.ExecuteReader();
            while (drMAX.Read())
            {
                if (drMAX[0].ToString() == "")
                {
                    txtcid.Text = Convert.ToString(1);
                }
                else
                {
                    txtcid.Text = drMAX[0].ToString();
                }
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {

            string strSave = "insert into Addcourse values(@ID,@Course_Name,@Total_Questions,@Total_Marks)";
            OleDbCommand cmdSave = new OleDbCommand(strSave, con);
            cmdSave.Parameters.AddWithValue("@ID", txtcid.Text);
            cmdSave.Parameters.AddWithValue("@Course_Name", TxtCourseNme.Text);
            cmdSave.Parameters.AddWithValue("@Total_Questions", txtTQ.Text);
            cmdSave.Parameters.AddWithValue("@Total_Marks", txttotalm.Text);
            cmdSave.ExecuteNonQuery();
            MessageBox.Show("Record Add....", "Addcourse");
        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            
            frmAdminInfo AA = new frmAdminInfo();
            AA.Show();
            this.Hide();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            
            StudentDash SAA = new StudentDash();
            SAA.Show();
            this.Hide();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
          
            Coursesdash CAA = new Coursesdash();
            CAA.Show();
            this.Hide();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
           
            QuestionsDash QAA=new QuestionsDash();
            QAA.Show();
            this.Hide();
        }

        private void lblCourseNme_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
