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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            update_costume();
            this.StartPosition = FormStartPosition.Manual;

            this.Location = new Point(400, 225);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();

            this.Hide();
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

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();

            this.Hide();
        }
    }
}
