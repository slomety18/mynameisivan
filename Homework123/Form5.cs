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
    public partial class Form5 : Form
    {
        public Form5()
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

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Привіт Гордоне!", "Учений");
            if (Form4.costume)
            {
                if (MessageBox.Show("Надіюсь ти пам'ятаєш для чого ти тут?", "Учений", MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    MessageBox.Show("Нагадаю задачу останній раз!", "Учений", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    MessageBox.Show("Тобі треба штовхнути візок із зразком аномального матеріалу (кристалом) по рейках до променя спектрометра", "Учений");
                    while (MessageBox.Show("Запам'ятав?", "Учений", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        MessageBox.Show("Тобі треба штовхнути візок із зразком аномального матеріалу (кристалом) по рейках до променя спектрометра", "Учений");
                    }
                    if (MessageBox.Show("Учений відкрив ворота.Увійти? (Увійшовши,ви не зможете повернутись назад)", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Form6 form6 = new Form6();
                        form6.Show();

                        this.Hide();
                    }

                }
                else
                {
                    if (MessageBox.Show("Учений відкрив ворота.Увійти? (Увійшовши,ви не зможете повернутись назад)", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Form6 form6 = new Form6();
                        form6.Show();

                        this.Hide();
                    }

                }
            }
            else
            {
                MessageBox.Show("Гордоне, тобі потрібно одягнути костюм щоб розпочати завдання!", "Учений");

            }

        }
    }
}
