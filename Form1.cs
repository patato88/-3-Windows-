using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ЛБ_3_разработка_простой_Windows_программы
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z;
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1==false)
            {
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return;
            }
            bool rez2 = double.TryParse(textBox2.Text, out y);
            if(rez2==false)
            {
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
            }
            z = (5 * Math.Sin(x) + 3 * Math.Cos(y)) * 5;
            string zStr = z.ToString();
            label4.Text = zStr;
            return;
        }
    }
}
