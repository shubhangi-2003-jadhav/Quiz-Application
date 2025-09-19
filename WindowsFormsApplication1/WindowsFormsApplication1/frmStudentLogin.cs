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
using System.Text.RegularExpressions;

namespace WindowsFormsApplication1
{
    public partial class frmStudentLogin : Form
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");
        public static string StdName="";

        public frmStudentLogin()
        {
            InitializeComponent();
        }

        private void frmStudentLogin_Load(object sender, EventArgs e)
        {
            con.Open();
        }

        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        private void btnloginstu_Click(object sender, EventArgs e)
        {
            this.Hide();
            string email = txtusername.Text;
            if (IsValidEmail(email))
            {

                string query = "SELECT * FROM Student_Registration WHERE Email_id=? AND password=?";

                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue("@Email_id", txtusername.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtpassword.Text.Trim());

                try
                {
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            StdName = reader[1].ToString();
                        }
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Open main application form here

                        //MessageBox.Show(StdName.ToString());
                        this.Hide();
                        frmChoosingTopic fs = new frmChoosingTopic();
                        fs.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Invalid Email Address", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
