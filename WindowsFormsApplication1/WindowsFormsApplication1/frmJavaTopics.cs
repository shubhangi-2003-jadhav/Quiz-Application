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
    public partial class frmJavaTopics : Form
    {
        public static string strBasicsofJava;

        public frmJavaTopics()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnInheritance.Text);
            bj.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnBasicsJava.Text);
            bj.Show();
        }

        private void btnStringHand_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnStringHand.Text);
            bj.Show();
        }

        private void java_topics_Load(object sender, EventArgs e)
        {

        }

        private void btnControlStruct_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnControlStruct.Text);
            bj.Show();
        }

        private void btnFun_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnFun.Text);
            bj.Show();
        }

        private void btnExceptionHdling_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnExceptionHdling.Text);
            bj.Show();
        }

        private void btnMultithread_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnMultithread.Text);
            bj.Show();
        }

        private void btnConstructor_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnConstructor.Text);
            bj.Show();
        }

        private void btnArray_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnArray.Text);
            bj.Show();
        }

        private void btnabstract_Click(object sender, EventArgs e)
        {
            frmTest bj = new frmTest(btnabstract.Text);
            bj.Show();
        }
    }
}
