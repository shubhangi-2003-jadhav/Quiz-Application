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
    public partial class aboutus : Form
    {
        public aboutus()
        {
            InitializeComponent();
        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            frmChoosingTopic Ct = new frmChoosingTopic();
            Ct.Show();
            this.Hide();

        }

        private void btnabout_Click(object sender, EventArgs e)
        {
            aboutus ab = new aboutus();
            ab.Show();
            this.Hide();
        }

        private void btnfeedback_Click(object sender, EventArgs e)
        {
            Feedback fd = new Feedback();
            fd.Show();
            this.Hide();
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
           
        }
    }
}
