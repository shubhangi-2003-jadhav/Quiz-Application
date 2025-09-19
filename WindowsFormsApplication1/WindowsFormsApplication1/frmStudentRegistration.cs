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
    public partial class frmStudentRegistration : Form
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");

        public frmStudentRegistration()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Registration_Load(object sender, EventArgs e)
        {
            con.Open();
            MAX();

        }

        private void MAX()
        {
            string strMAX = "SELECT max(studentid)+1 FROM Student_Registration";
            OleDbCommand cmdMAX = new OleDbCommand(strMAX, con);
            OleDbDataReader drMAX = cmdMAX.ExecuteReader();
            while (drMAX.Read())
            {
                if (drMAX[0].ToString() == "")
                {
                    txtSID.Text = Convert.ToString(1);
                }
                else
                {
                    txtSID.Text = drMAX[0].ToString();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            string strSave = "insert into Student_Registration values(@studentid,@studentname,@mobileno,@Email_id,@studentclass,@username,@password)";
            OleDbCommand cmdSave = new OleDbCommand(strSave,con);
            cmdSave.Parameters.AddWithValue("@studentid",txtSID.Text);
            cmdSave.Parameters.AddWithValue("@studentname",txtName.Text);
            cmdSave.Parameters.AddWithValue("@mobileno",txtMobile.Text);
            cmdSave.Parameters.AddWithValue("@Email_id",txtEmail.Text);
            cmdSave.Parameters.AddWithValue("@studentclass",cmbClass.Text);
            cmdSave.Parameters.AddWithValue("@username",txtpwd.Text);
            cmdSave.Parameters.AddWithValue("@password",txtCnfpassword.Text);


            if (string.IsNullOrEmpty(txtName.Text))
            {
                errorProvider1.SetError(txtName, "Student Name is required");
                MessageBox.Show("Please Enter Student Name");
                {
                    errorProvider1.SetError(txtName, " ");
                    txtName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(txtMobile.Text))
            {
                errorProvider1.SetError(txtMobile, "Mobile Number is required");
                MessageBox.Show("Please Enter Mobile Number");
                {
                    errorProvider1.SetError(txtMobile, " ");
                    txtMobile.Focus();
                    return;
                }
            }

            string mobileNumberPattern = @"^[0-9]{10}$";
            if (!Regex.IsMatch(txtMobile.Text, mobileNumberPattern))
            {
                errorProvider1.SetError(txtMobile, "invalid Mobile Number. Please enter a 10 digit Number.");
                {
                    MessageBox.Show("Invalid Mobile Number.Please enter a 10 digit Number.");
                    txtMobile.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Email is required");
                MessageBox.Show("Please Enter Email iD");
                {
                    errorProvider1.SetError(txtEmail, " ");
                    txtEmail.Focus();
                    return;
                }
            }

            string emailpattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            string trimmedEmail = txtEmail.Text.Trim();
            if (!Regex.IsMatch(trimmedEmail, emailpattern))
            {
                errorProvider1.SetError(txtEmail, "Invalid email ID");
                {
                    MessageBox.Show("Please Enter a valid email address(e.g., example123@gmail.com");
                    txtEmail.Focus();
                    return;
                }
            }


            if (string.IsNullOrEmpty(txtpwd.Text))
            {
                errorProvider1.SetError(txtpwd, "Password is required");
                MessageBox.Show("Please Enter Password");
                {
                    errorProvider1.SetError(txtpwd, " ");
                    txtpwd.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(txtCnfpassword.Text))
            {
                errorProvider1.SetError(txtCnfpassword, "Confirm Password is required");
                MessageBox.Show("Please Enter Confirm Password");
                {
                    errorProvider1.SetError(txtCnfpassword, " ");
                    txtCnfpassword.Focus();
                    return;
                }
            }

            if (txtpwd.Text != txtCnfpassword.Text)
            {
                errorProvider1.SetError(txtCnfpassword, "Password Do Not Match");
                MessageBox.Show("Password does not Match.Please enter the Correct Password");
                {
                    errorProvider1.SetError(txtCnfpassword, "");
                    txtCnfpassword.Focus();
                    return;
                }
            }
            


            cmdSave.ExecuteNonQuery();
            MessageBox.Show("Record Save....", "Registration");
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegReset_Click(object sender, EventArgs e)
        {
            clear();

        }
        private void clear()
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtMobile.Text = "";
            txtpwd.Text = "";
            txtCnfpassword.Text = "";

            this.Hide();
            UserAdminLogin Ua = new UserAdminLogin();
            Ua.Show();
          
        }


        private void txtpwd_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
