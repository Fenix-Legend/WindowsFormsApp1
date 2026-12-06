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
        List<Mods> mods = new List<Mods>();
        private string filePath = "mods.txt";

        public Form1()
        {
            InitializeComponent();
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 3)
                    {
                        Mods loadedMod = new Mods(parts[0], parts[1], parts[2]);
                        mods.Add(loadedMod);
                        listBox1.Items.Add(loadedMod);
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
             string.IsNullOrWhiteSpace(txtVerison.Text) ||
            string.IsNullOrWhiteSpace(txtCategory.Text) ) return;

            Mods newMod = new Mods(txtName.Text, txtVerison.Text, txtCategory.Text);
            mods.Add(newMod);
            listBox1.Items.Add(newMod);
           
           SaveModsToFile();

            txtName.Clear();
            txtVerison.Clear();
            txtCategory.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                mods.Remove((Mods)listBox1.SelectedItem);
                listBox1.Items.Remove(listBox1.SelectedItem);
                SaveModsToFile();
            }
        }
        private void SaveModsToFile()
        {
            List<string> lines = new List<string>();
            foreach (Mods mod in mods)
            {
                lines.Add($"{mod.Name}|{mod.Version}|{mod.Category}");
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}