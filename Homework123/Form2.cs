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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();

            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Привіт Гордоне! Ти пам'ятаєш свою  задачу?", "Учений", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                MessageBox.Show("Тоді вперед! Ти можеш це зробити!", "Учений");
            }
            else
            {
                MessageBox.Show("Тоді я нагадаю тобі твою задачу!", "Учений");
                MessageBox.Show("Ти маєш піти надягнути костюм та повернутися до воріт в тестову кімнату!", "Учений");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();

            this.Hide();
        }
    }
}
