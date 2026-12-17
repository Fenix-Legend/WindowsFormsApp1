using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
     

        public Form1()
        {
            InitializeComponent();
        }
        private void button_Copy(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("TextBox1 is empty. Please enter some text to copy.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
           
                Clipboard.SetText(textBox1.Text);
        
            
        }
        private void button_Paste(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                textBox2.Text = Clipboard.GetText();
            }
            else
            {
                MessageBox.Show("Clipboard is empty. Please copy some text first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}