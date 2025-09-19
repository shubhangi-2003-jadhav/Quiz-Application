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
    public partial class Feedback : Form
    {
        OleDbConnection cn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");
        string strQ1 = "";
        string strQ2 = "";
        string strQ3 = "";
        string strQ4 = "";

        public Feedback()
        {
            InitializeComponent();
        }

        private void LoadQuestions()
        {
            
        }

        private void DisplayQuestion(int index)
        {
           
        }

        private void btnhome_Click(object sender, EventArgs e)
        {

            frmChoosingTopic CT = new frmChoosingTopic();
            CT.Show();
            this.Hide();
        }

        private void btnabout_Click(object sender, EventArgs e)
        {

            aboutus ab = new aboutus();
            ab.Show();
            this.Hide();
        }

        private void btnfeedback_Click(object sender, EventArgs e)
        {

            Feedback fd = new Feedback();
            fd.Show();
            this.Hide();
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {

           
        }

        private void btnnxt_Click(object sender, EventArgs e)
        {
            if (Q1Op1.Checked == true)
            {
                strQ1 = "Excellent";
            }
            else if (Q1Op2.Checked == true)
            {
                strQ1 = "Good";
            }
            else if (Q1Op3.Checked == true)
            {
                strQ1 = "Fair";
            }
            else if (Q1Op4.Checked == true)
            {
                strQ2 = "Poor";
            }

            if (Q2Op1.Checked == true)
            {
                strQ2 = "Strongly Agree";
            }
            else if (Q2Op2.Checked == true)
            {
                strQ2 = "Agree";
            }
            else if (Q2Op3.Checked == true)
            {
                strQ2 = "Neutral";
            }
            else if (Q2Op4.Checked == true)
            {
                strQ2 = "Disagree";
            }

            if (Q3Op1.Checked == true)
            {
                strQ3 = "Yes";
               
            }
            else if (Q3Op2.Checked == true)
            {
                strQ3 = "No";
            }
           

            if (Q4Op1.Checked == true)
            {
                strQ4 = "Very likely";
            }
            else if (Q4Op2.Checked == true)
            {
                strQ4 = "Likely";
            }
            else if (Q4Op3.Checked == true)
            {
                strQ4 = "Neutral";
            }
            else if (Q4Op4.Checked == true)
            {
                strQ4 = "Unlikely";
            }
            string strSave = "insert into feedback(Student_Full_Name,Q1,Q2,Q3,Q4) values(@Student_Full_Name,'"+strQ1+"','"+strQ2 +"','"+strQ3 +"','"+strQ4 +"')";
            OleDbCommand cmdsave = new OleDbCommand(strSave,cn);
            cmdsave.Parameters.AddWithValue("@Student_Full_Name", txtFname.Text);

            if (string.IsNullOrEmpty(txtFname.Text))
            {
                errorProvider1.SetError(txtFname, "Student Name is required");
                MessageBox.Show("Please Enter Student Name");
                {
                    errorProvider1.SetError(txtFname, " ");
                    txtFname.Focus();
                    return;
                }
            }
            cmdsave.ExecuteNonQuery();
            MessageBox.Show("Feedback Save...", "Save");
        }

        private void Feedback_Load(object sender, EventArgs e)
        {
            cn.Open();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}