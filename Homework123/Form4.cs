using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Homework123
{
    public partial class Form4 : Form
    {
        bool costume = false;
        public Form4()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            costume = true;
            pictureBox1.Image = Properties.Resources.THE_Gordon_Freeman;
            update_costume();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
             
            costume = false;
            update_costume();
        }
        public void update_costume()
        {
            if (costume)
            {
                pictureBox1.Image = Properties.Resources.THE_Gordon_Freeman;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.Gordon_blue_shift_model_hd_Background_Removed;
            }
        }
    }
}
