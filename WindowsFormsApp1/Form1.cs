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
        double totalSum = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }
            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back)
            {
                return;
            }
            if (e.KeyChar == ',' && !textBox1.Text.Contains(",") && textBox1.Text.Length > 0)
            {
                return;
            }
            e.Handled = true;


        }
        private void buttonClickAdd(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double amount))
            {
                totalSum += amount;
                textBox3.AppendText($"{textBox2.Text} — {amount} грн\r\n");
                label1.Text = $"Total: {totalSum:F2} грн";
                textBox1.Clear();
                textBox2.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }
        private void buttonClickPrint(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string textToPrint = textBox3.Text + "\r\n" + label1.Text;
            e.Graphics.DrawString(textToPrint, textBox3.Font, Brushes.Black, e.MarginBounds);
        }
    private void buttonClickSave(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string content = textBox3.Text + "\r\n" + label1.Text;
                File.WriteAllText(saveDialog.FileName, content);
            }
        }
    } 
}