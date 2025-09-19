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
    public partial class frmAdminRegistration : Form
    {
        OleDbConnection cn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");

        public frmAdminRegistration()
        {
            InitializeComponent();
        }

        private void frmAdminRegistration_Load(object sender, EventArgs e)
        {
            this.Hide();
            cn.Open();
            MAX();

        }
        // public bool IsValidEmail(string email)
        //{
        //  if (string.IsNullOrWhiteSpace(email))
        //    return false;
        //string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        //return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);


        // }



        private void MAX()
        {
            string strMAX = "SELECT max(Admin_ID)+1 FROM admin_Registration";
            OleDbCommand cmdMAX = new OleDbCommand(strMAX, cn);
            OleDbDataReader drMAX = cmdMAX.ExecuteReader();
            while (drMAX.Read())
            {
                if (drMAX[0].ToString() == "")
                {
                    txtAdminId.Text = Convert.ToString(1);
                }
                else
                {
                    txtAdminId.Text = drMAX[0].ToString();
                }
            }
        }

        private void btnAdminSave_Click(object sender, EventArgs e)
        {
            string strSaveAdmin = "insert into admin_Registration values(@Admin_ID,@Admin_Name,@Qualification,@Mobile_Number,@Email_ID,@Password,@Confirm_Password)";
            OleDbCommand cmdSave = new OleDbCommand(strSaveAdmin, cn);
            cmdSave.Parameters.AddWithValue("@Admin_ID", txtAdminId.Text);
            cmdSave.Parameters.AddWithValue("@Admin_Name", txtAdminName.Text);
            cmdSave.Parameters.AddWithValue("@Qualification", cmbQualification.Text);
            cmdSave.Parameters.AddWithValue("@Mobile_Number", txtAdminMbNo.Text);
            cmdSave.Parameters.AddWithValue("@Email_ID", txtAdminEmail.Text);
            cmdSave.Parameters.AddWithValue("@Password", txtAdminPwd.Text);
            cmdSave.Parameters.AddWithValue("@Confirm_Password", txtCnPwd.Text);
            /* cmdSave.ExecuteNonQuery();
             MessageBox.Show("Record Save....", "admin_Registration");

             this.Hide();
             frmSelectAdminLogin fr = new frmSelectAdminLogin();
             fr.Show();*/

            if (string.IsNullOrEmpty(txtAdminName.Text))
            {
                errorProvider1.SetError(txtAdminName, "Admin Name is required");
                MessageBox.Show("Please Enter Admin Name");
                {
                    errorProvider1.SetError(txtAdminName, " ");
                    txtAdminName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(cmbQualification.Text))
            {
                errorProvider1.SetError(cmbQualification, "Qualification is required");
                MessageBox.Show("Please Enter Your Qualification");
                {
                    errorProvider1.SetError(cmbQualification, " ");
                    txtAdminName.Focus();
                    return;
                }
            }
            if (string.IsNullOrEmpty(txtAdminMbNo.Text))
            {
                errorProvider1.SetError(txtAdminMbNo, "Mobile Number is required");
                MessageBox.Show("Mobile Number is required");
                {
                    errorProvider1.SetError(txtAdminMbNo, " ");
                    txtAdminName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(txtAdminEmail.Text))
            {
                errorProvider1.SetError(txtAdminEmail, "Email is required");
                MessageBox.Show("Please Enter the Email");
                {
                    errorProvider1.SetError(txtAdminEmail, " ");
                    txtAdminName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(txtAdminPwd.Text))
            {
                errorProvider1.SetError(txtAdminPwd, "Password is required");
                MessageBox.Show("Password is required");
                {
                    errorProvider1.SetError(txtAdminPwd, " ");
                    txtAdminName.Focus();
                    return;
                }
            }

            if (string.IsNullOrEmpty(txtCnPwd.Text))
            {
                errorProvider1.SetError(txtCnPwd, "Confirm Password is required");
                MessageBox.Show("Please enter the Confirm Password");
                {
                    errorProvider1.SetError(txtCnPwd, " ");
                    txtAdminName.Focus();
                    return;
                }
            }
            string mobileNumberPattern = @"^[0-9]{10}$";
            if (!Regex.IsMatch(txtAdminMbNo.Text, mobileNumberPattern))
            {
                errorProvider1.SetError(txtAdminMbNo, "invalid Mobile Number. Please enter a 10 digit Number.");
                {
                    MessageBox.Show("Invalid Mobile Number.Please enter a 10 digit Number.");
                    txtAdminMbNo.Focus();
                    return;
                }
            }


             string emailpattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
             string trimmedEmail = txtAdminEmail.Text.Trim();
             if (!Regex.IsMatch(trimmedEmail, emailpattern))
             {
                 errorProvider1.SetError(txtAdminEmail, "Invalid email ID");
                 {
                     MessageBox.Show("Please Enter a valid email address(e.g., example123@gmail.com");
                     txtAdminEmail.Focus();
                     return;
                 }
             }

             if (txtAdminPwd.Text != txtCnPwd.Text)
             {
                 errorProvider1.SetError(txtCnPwd, "Password Do Not Match");
                 MessageBox.Show("Password does not Match");
                 {
                     errorProvider1.SetError(txtCnPwd, "");
                     txtCnPwd.Focus();
                     return;
                 }
             }
            
            
             cmdSave.ExecuteNonQuery();
             MessageBox.Show("Record Save....", "admin_Registration");

             this.Hide();
             frmSelectAdminLogin fr = new frmSelectAdminLogin();
             fr.Show();


        }

        private void btnAdminReset_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void clear()
        {
            txtAdminName.Text = "";
            cmbQualification.Text = "";
            txtAdminMbNo.Text = "";
            txtAdminEmail.Text = "";
            txtAdminPwd.Text = "";
            txtCnPwd.Text = "";
        }


        private void txtAdminId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAdminName_TextChanged(object sender, EventArgs e)
        {
            // ErrorProvider class;
            //  ErrorProvider errorProvider1=new ErrorProvider();
            // if(string.IsNullOrEmpty(txtAdminName.Text))
            //{
            //    errorProvider1.SetError(AdminName, TextBox, "Admin Name is required");
            // }
        }

        private void txtAdminEmail_TextChanged(object sender, EventArgs e)
        {
            /*string emailpattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            string trimmedEmail = txtAdminEmail.Text.Trim();
            if (!Regex.IsMatch(trimmedEmail, emailpattern))
            {
                errorProvider1.SetError(txtAdminEmail, "Invalid email ID");
                     
            }
            else
            {
                errorProvider1.SetError(txtAdminEmail, "");
            }*/
        }
    }
}


