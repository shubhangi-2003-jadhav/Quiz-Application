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
    public partial class Help : Form
    {
        public Help()
        {
            InitializeComponent();
        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            
            frmChoosingTopic Ct = new frmChoosingTopic();
            Ct.Show();
        }

        private void btnabout_Click(object sender, EventArgs e)
        {
           
            aboutus ab = new aboutus();
            ab.Show();
        }

        private void btnfeedback_Click(object sender, EventArgs e)
        {
        
            Feedback Fd = new Feedback();
            Fd.Show();
        }

        private void btnhelp_Click(object sender, EventArgs e)
        {
            
            Help Hp = new Help();
            Hp.Show();
        }
    }
}
