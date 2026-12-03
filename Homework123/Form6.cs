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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            update_costume();
            this.StartPosition = FormStartPosition.Manual;

            this.Location = new Point(400, 225);
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
        public void update_costume()
        {
            if (Form4.costume)
            {
                pictureBox1.Image = Properties.Resources.THE_Gordon_Freeman;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.Gordon_blue_shift_model_hd_Background_Removed;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
