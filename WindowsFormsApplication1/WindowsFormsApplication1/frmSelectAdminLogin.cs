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
    public partial class frmSelectAdminLogin : Form
    {
        public frmSelectAdminLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            Login_page LP = new Login_page();
            LP.Show();
            this.Hide();

        }

        private void btnAdminSignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminRegistration AdReg = new frmAdminRegistration();
            AdReg.Show();
        }
    }
}
