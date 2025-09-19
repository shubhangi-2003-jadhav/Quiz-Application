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
    public partial class frmSelectLogin : Form
    {
        public frmSelectLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            frmStudentLogin StudL = new frmStudentLogin();
            StudL.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmStudentRegistration StudReg = new frmStudentRegistration();
            StudReg.Show();
        }

        private void page2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
