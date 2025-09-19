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
    public partial class frmCTopics : Form
    {
        public frmCTopics()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void frmCTopics_Load(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void btnString_Click(object sender, EventArgs e)
        {

        }

        private void btnVariable_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnVariable.Text);
            bj.Show();
        }

        private void btnControlFLow_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnControlFLow.Text);
            bj.Show();
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnPoint.Text);
            bj.Show();
        }

        private void btnFun_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnFun.Text);
            bj.Show();
        }

        private void btnArray_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnArray.Text);
            bj.Show();
        }

        private void btnMemorymgt_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnMemorymgt.Text);
            bj.Show();
        }
    }
}
