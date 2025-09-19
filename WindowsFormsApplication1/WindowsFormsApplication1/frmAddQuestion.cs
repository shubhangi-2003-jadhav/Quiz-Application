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
    public partial class frmAddQuestion : Form
    {
        OleDbConnection cn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");
        public frmAddQuestion()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            cn.Open();
            MAX();
            showSubject();
            
        }

        private void displayQuestion()
        {
            DataSet ds = new DataSet();
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Questions_Answers where Subject='"+ cmbSelectSubject.Text +"'", cn);
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }
        private void showSubject()
        {
            OleDbCommand cmdShow = new OleDbCommand("select SubjectName from add_Subject",cn);
            OleDbDataReader drShow = cmdShow.ExecuteReader();
            while (drShow.Read())
            {
                cmbSub.Items.Add(drShow[0].ToString());
                cmbSelectSubject.Items.Add(drShow[0].ToString());
            }
        }

        private void MAX()
        {
            string strMAX = "SELECT max(Q_ID)+1 FROM Questions_Answers";
            OleDbCommand cmdMAX = new OleDbCommand(strMAX,cn);
            OleDbDataReader drMAX = cmdMAX.ExecuteReader();
            while (drMAX.Read())
            {
                if (drMAX[0].ToString() == "")
                {
                    txtQid.Text = Convert.ToString(1);
                }
                else
                {
                    txtQid.Text = drMAX[0].ToString();
                }
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtQid.Text != "" && txtQue.Text != "" && txtOp1.Text != "" && txtOp2.Text != "" && txtOp3.Text != "" && txtOp4.Text != "")
            {
                string strsaved = "insert into Questions_Answers values(@Q_Id,@Q_name,@OptionA,@OptionB,@OptionC,@OptionD,@Correct_Ans,@Subject,@Topic)";
                OleDbCommand cmdsave = new OleDbCommand(strsaved, cn);
                cmdsave.Parameters.AddWithValue("@Q_Id", txtQid.Text);
                cmdsave.Parameters.AddWithValue("Q_name", txtQue.Text);
                cmdsave.Parameters.AddWithValue("@OptionA", txtOp1.Text);
                cmdsave.Parameters.AddWithValue("@OptionB", txtOp2.Text);
                cmdsave.Parameters.AddWithValue("@OptionC", txtOp3.Text);
                cmdsave.Parameters.AddWithValue("@OptionD", txtOp4.Text);
                cmdsave.Parameters.AddWithValue("@Correct_Ans", txtAns.Text);
                cmdsave.Parameters.AddWithValue("@Subject", cmbSub.Text);
                cmdsave.Parameters.AddWithValue("@Topic", cmbTopic.Text);
                cmdsave.ExecuteNonQuery();
                MessageBox.Show("Record Saved Successfully...", "Questions_Answers");
                clear();
                MAX();
            }
            else
            {
                MessageBox.Show("Please Enter All Fields", "Save");
            }
        }

        private void clear()
        {
            txtQue.Text = "";
            txtOp1.Text = "";
            txtOp2.Text = "";
            txtOp3.Text = "";
            txtOp4.Text = "";
            txtAns.Text = "";
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cmbSub_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTopic.Items.Clear();
            OleDbCommand cmdshowTopic = new OleDbCommand("select topic from add_Topic where SubjectName='"+ cmbSub.Text +"'",cn);
            OleDbDataReader drshowTopic = cmdshowTopic.ExecuteReader();
            while (drshowTopic.Read())
            {
                cmbTopic.Items.Add(drshowTopic[0].ToString());
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            txtAns.Text = txtOp1.Text.ToString();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            txtAns.Text = txtOp2.Text.ToString();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            txtAns.Text = txtOp3.Text.ToString();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            txtAns.Text = txtOp4.Text.ToString();
        }

        private void cmbSelectSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            displayQuestion();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtQid.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtQue.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtOp1.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtOp2.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtOp3.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                txtOp4.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                txtAns.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdminDash_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminInfo ADq = new frmAdminInfo();
            ADq.Show();
        }

        private void btnAdStud_Click(object sender, EventArgs e)
        {
            this.Hide();
            StudentDash SA = new StudentDash();
            SA.Show();
        }

        private void btnAdCource_Click(object sender, EventArgs e)
        {
            this.Hide();
            Coursesdash CA = new Coursesdash();
            CA.Show();
        }

        private void btnAdQue_Click(object sender, EventArgs e)
        {
            this.Hide();
            QuestionsDash QA = new QuestionsDash();
            QA.Show();
        }

        private void txtQid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
