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
        public static bool costume = false;
        public Form4()
        {
            InitializeComponent();
            update_costume();
            this.StartPosition = FormStartPosition.Manual;

            this.Location = new Point(400, 225);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (costume)
            {
                MessageBox.Show("Ви вже вдягнули костюм!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                costume = true;
            }
     
            
            update_costume();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (costume)
            {
                costume = false;
            }
            else
            {
                MessageBox.Show("Ви ще не вдягнули костюм!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();

            this.Hide();
        }
    }
}
