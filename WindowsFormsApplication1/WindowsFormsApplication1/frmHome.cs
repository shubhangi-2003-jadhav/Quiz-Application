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
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserAdminLogin UA = new UserAdminLogin();
            UA.Show();             
     }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddQuestion add = new frmAddQuestion();
            add.Show();
        }
    }
}
