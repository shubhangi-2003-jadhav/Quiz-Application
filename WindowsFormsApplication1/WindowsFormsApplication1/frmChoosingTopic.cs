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
    public partial class frmChoosingTopic : Form
    {
        public static string strSubject = "";

        public frmChoosingTopic()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            strSubject = btnClang.Text;
            frmCTopics clang = new frmCTopics();
            clang.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            DataStructure DS = new DataStructure();
            DS.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            strSubject = btnJava.Text;
            frmJavaTopics jt = new frmJavaTopics();
            jt.Show();

            this.Hide();
        }

        private void choosing_topic_Load(object sender, EventArgs e)
        {
            lblStdName.Text = frmStudentLogin.StdName.ToString();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void Sidebartimer3_Tick(object sender, EventArgs e)
        {
            

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCpp_Click(object sender, EventArgs e)
        {
            Cpp cp = new Cpp();
            cp.Show();
        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            
            frmChoosingTopic ch = new frmChoosingTopic();
            ch.Show(); 
        }
        private void btnabout_Click(object sender, EventArgs e)
        {
            aboutus ab = new aboutus();
            ab.Show();
        }

        private void btnfeedback_Click(object sender, EventArgs e)
        {           
            Feedback fd = new Feedback();
            fd.Show();
            
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
            
            
        }

        private void lblStdName_Click(object sender, EventArgs e)
        {
            
        }

        private void btnPython_Click(object sender, EventArgs e)
        {
            Python py = new Python();
            py.Show();
        }

        private void btnPHP_Click(object sender, EventArgs e)
        {
            Php a = new Php();
            a.Show();
        }

        private void bntHTML_Click(object sender, EventArgs e)
        {
            html ht = new html();
            ht.Show();
        }

        private void btnDotnet_Click(object sender, EventArgs e)
        {
           
        }

        private void btnCSS_Click(object sender, EventArgs e)
        {
           
        }
    }
}
