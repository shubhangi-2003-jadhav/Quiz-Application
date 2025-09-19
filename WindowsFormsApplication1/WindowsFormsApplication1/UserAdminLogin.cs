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
    public partial class UserAdminLogin : Form
    {
        public UserAdminLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            frmSelectLogin Slog = new frmSelectLogin();
            Slog.Show();
        }

        private void btnAdLog_Click(object sender, EventArgs e)
        {
            frmSelectAdminLogin SAL = new frmSelectAdminLogin();
            SAL.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
