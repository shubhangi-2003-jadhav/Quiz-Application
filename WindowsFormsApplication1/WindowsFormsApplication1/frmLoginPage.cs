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
    public partial class Login_page : Form
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");
        public static string AdminName = "";

        public Login_page()
        {
            InitializeComponent();
        }
        private void Login_page_Load(object sender, EventArgs e)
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


        private void button1_Click(object sender, EventArgs e)
        {

            this.Hide();
            string email = txtusername.Text;
            if (IsValidEmail(email))
            {

                string query = "SELECT * FROM admin_Registration WHERE Email_ID=? AND Password=?";

                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue("@Email_id", txtusername.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPasword.Text.Trim());

                try
                {
                    OleDbDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            AdminName = reader[1].ToString();
                        }
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // Open main application form here

                        //MessageBox.Show(StdName.ToString());
                        this.Hide();
                        frmAdminInfo fm = new frmAdminInfo();
                        fm.Show();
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
            //this.Hide();
          // if (txtusername.Text == "admin" && txtPasword.Text == "admin")
            
           // {
                
             //   this.Hide();
               // frmAdminInfo DS = new frmAdminInfo();
                //DS.Show();
               
            //}
            //else
            //{
              //  MessageBox.Show("This User name or Password is Incorrect,Try Again");
               //txtusername.Clear();
               //txtPasword.Clear();
                
            //}
        }

        private void label2_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtPasword.Clear();
            txtusername.Focus();
           


        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

       // private void Login_page_Load(object sender, EventArgs e)
       // {

       // }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
