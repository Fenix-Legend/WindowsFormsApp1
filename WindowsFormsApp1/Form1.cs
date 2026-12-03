using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            bool isFirstOk = int.TryParse(textBox1.Text, out int a);
            bool isSecondOk = int.TryParse(textBox2.Text, out int b);

            if (!isFirstOk || !isSecondOk)
            {
                MessageBox.Show("Введіть коректні цілі числа в обидва поля!", "Помилка");
                return;
            }
            int result = a ^ b;
            label1.Text = $"Результат XOR: {result}";
        }   
    }
}