using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                return;

            }
            if ( e.KeyChar == ',' && !textBox1.Text.Contains(",") && textBox1.Text.Length > 0)
            {
                return;
            }
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double value))
            {
                label1.Text = $"You entered: {value}";
            }
            else
            {
                label1.Text = "Invalid input. Please enter a valid number.";
            }


        }
    }
}